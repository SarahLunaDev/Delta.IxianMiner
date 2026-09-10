namespace Delta
{
    using System.Net;
    using System.Runtime.CompilerServices;
    using System.Security.Cryptography;

    using Delta.Crypto;
    using Delta.JsonRpc;
    using Delta.JsonRpc.Ixian;
    using Delta.Utils;



    //Currently Working and having a nice hash rate at about 900KH's-1,5MH with Node running on same machine with AMD FX8350 
    public class PoCWMiner
    {

        private const int nonceLength = 32;

        private ulong currentBlockHeight = 0; // Mining block number

        private ulong lastFoundBlockHeight = 0;

        public IxiNumber solvingDifficulty { get; private set; } = 0;


        private long hashesPerSecond = 0; // Total number of hashes per second

        private long toalFoundShares = 0; // Total number of Shares
        private long acceptedShares = 0; // Total number of accepted Shares
        private long redjectedShares = 0; // Total number of accepted Shares

        private DateTime lastStatTime; // Last statistics output time


        private volatile bool started = false;

        private volatile bool shouldStop = false; // flag to signal shutdown of threads

        private readonly object _stateLock = new();

        private JsonRpcClient ApiClient;

        private Dictionary<String, String> ApiClientParameters;

        public PoCWMiner(JsonRpcClient apiClient)
        {
            this.ApiClient = apiClient;
            this.lastStatTime = DateTime.MinValue;

            this.ApiClientParameters = new Dictionary<String, String>();
            this.ApiClientParameters.Add("id", Guid.NewGuid().ToString());
            if (MinerConfig.workername != null)
            {
                this.ApiClientParameters.Add("worker", MinerConfig.workername);
            }
            if (MinerConfig.wallet != null)
            {
                this.ApiClientParameters.Add("wallet", MinerConfig.wallet);
            }
            this.ApiClientParameters.Add("hr", "0");
            this.ApiClientParameters.Add("miner", MinerConfig.version);
        }

        // Starts the mining threads
        public bool Start(uint miningThreads)
        {
            if (started)
            {
                return false;
            }
            started = true;

            if (miningThreads == 0 || miningThreads > Environment.ProcessorCount)
            {
                miningThreads = (UInt32)Environment.ProcessorCount;
            }
            Console.WriteLine("[Miner]: Start Mining with {0} threads on {1} logical processors.", miningThreads, Environment.ProcessorCount);

            shouldStop = false;

            // Start primary mining thread
            Thread manager_thread = new Thread(ThreadLoop);
            manager_thread.Name = "Miner_Manager_Thread";
            manager_thread.IsBackground = true;
            manager_thread.Start();

            // Start secondary worker threads
            for (uint i = 0; i < miningThreads; i++)
            {
                Thread worker_thread = new Thread(SecondaryThreadLoop);
                worker_thread.Name = "Miner_Worker_Thread_#" + i.ToString();
                worker_thread.IsBackground = true;
                worker_thread.Start();
            }

            return true;
        }

        // Signals all the mining threads to stop
        public bool Stop()
        {
            Console.WriteLine("[Miner]: Stopped Mining.");
            shouldStop = true;
            started = false;
            return true;
        }

        private void ThreadLoop()
        {
            while (!shouldStop)
            {
                try
                {
                    this.UpdateActiveBlock();
                    this.UpdateStats();
                }
                catch (Exception e)
                {
                    Console.WriteLine("[Miner]: Exception occurred in SignerPowMiner.ThreadLoop(): " + e);
                }
                Thread.Sleep(1000);
            }
        }

        private int updateCounter = 27;

        private void UpdateStats()
        {
            {
                var now = DateTime.UtcNow;
                var elapsed = (now - lastStatTime).TotalSeconds;

                if (elapsed >= 1.0) 
                {
                    long currentHashes = Interlocked.Exchange(ref hashesPerSecond, 0);
                    double hashrate = currentHashes / elapsed;
                    this.ApiClientParameters.AddOrUpdate("hr", ((int)hashrate).ToString());
                    Console.Title = String.Format("[Miner]: Block Height: {0}, Found Shares: {1}, Accepted: {2}, Rejected: {3} Hashrate: {4}", this.currentBlockHeight, this.toalFoundShares, this.acceptedShares, this.redjectedShares, this.FormatHashrate(hashrate));
                    lastStatTime = now;
                    updateCounter++;
                    if (updateCounter == 30)
                    {
                        Console.WriteLine("[Miner]: Block Height: {0}, Found Shares: {1}, Accepted: {2}, Rejected: {3} Hashrate: {4}", this.currentBlockHeight, this.toalFoundShares, this.acceptedShares, this.redjectedShares, this.FormatHashrate(hashrate));
                        updateCounter = 0;
                    }
                }
            }
        }

        private void IncreaseHashRate()
        {
            Interlocked.Increment(ref hashesPerSecond);
        }

        private string FormatHashrate(double hashrate)
        {
            if (hashrate >= 1_000_000_000_000)
                return $"{hashrate / 1_000_000_000_000:F3} TH/s";
            if (hashrate >= 1_000_000_000)
                return $"{hashrate / 1_000_000_000:F3} GH/s";
            if (hashrate >= 1_000_000)
                return $"{hashrate / 1_000_000:F3} MH/s";
            if (hashrate >= 1_000)
                return $"{hashrate / 1_000:F3} KH/s";

            return $"{hashrate} H/s";
        }

        // WorkerThread
        private void SecondaryThreadLoop()
        {
            ulong blockHeight = 0;
            byte[] challenge = new byte[0];
            byte[] startNonce = new byte[0];
            byte[] nonce = new byte[0];
            byte[] challengeWithNonce = new byte[0];
            IxiNumber difficulty = 0;
            while (!shouldStop)
            {
                try
                {
                    // Wenn Keine arbeit warte eine halbe sekunde
                    if (currentBlockHeight == 0)
                    {
                        Thread.Sleep(500);
                        continue;
                    }


                    // Nur wenn die Aktuelle Block Höhe anders ist, holen wir uns die neue aufgabe
                    if (blockHeight != currentBlockHeight)
                    {
                        SigningChallenge? work = null;
                        lock (_stateLock)
                        {
                            work = this.GetWork();

                        }
                        if (work != null)
                        {
                            // CSPRNG ist thread-sicher und braucht kein Lock!
                            startNonce = this.RandomNonce(nonceLength);
                            nonce = new byte[startNonce.Length];
                            Buffer.BlockCopy(startNonce, 0, nonce, 0, startNonce.Length);

                            challenge = new byte[work.Challenge?.Length ?? 0];
                            challengeWithNonce = new byte[(work.Challenge?.Length ?? 0) + nonce.Length];
                            Buffer.BlockCopy(work.Challenge ?? Array.Empty<byte>(), 0, challenge, 0, work.Challenge?.Length ?? 0);
                            Buffer.BlockCopy(work.Challenge ?? Array.Empty<byte>(), 0, challengeWithNonce, 0, work.Challenge?.Length ?? 0);
                            Buffer.BlockCopy(nonce, 0, challengeWithNonce, work.Challenge?.Length ?? 0, nonce.Length);

                            difficulty = new IxiNumber(work.MinimalDifficulty.Amount);
                            blockHeight = work.BlockHeight;
                        }
                    }
                    this.CalculateHash(blockHeight, challenge, startNonce, nonce, challengeWithNonce, difficulty);
                }
                catch (Exception e)
                {
                    Thread.Sleep(500);
                    Console.WriteLine("[Miner]: Exception occurred in SignerPowMiner.secondaryThreadLoop(): " + e);
                }
            }

        }

        // PoW = sha3_512sq(BlockNum + BlockChecksum + RecipientAddress + pubKeyHash + Nonce)
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void CalculateHash(ulong blockHeight, byte[] challenge, byte[] startNonce, byte[] nonce, byte[] challengeWithNonce, IxiNumber activeSolvingDifficulty)
        {

            this.IncreaseNonce(challengeWithNonce, nonceLength);
            this.IncreaseHashRate();//hashesPerSecond++;

            byte[] hash = CryptoManager.SHA3_512SQ(challengeWithNonce);
            var status = this.ProcessSolution(hash, challenge, startNonce, nonce, challengeWithNonce, nonceLength, activeSolvingDifficulty, blockHeight);

            if (status.difficulty > activeSolvingDifficulty)
            {
                //Test
                //activeSolvingDifficulty = status.difficulty;
                lastFoundBlockHeight = blockHeight;
            }

        }

        // Process found solution and temporarily store it if valid
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private (IxiNumber difficulty, SigningSolution? solution) ProcessSolution(byte[] hash, byte[] challenge, byte[] startNonce, byte[] nonce, byte[] challengeWithNonce, int nonceLen, IxiNumber solvingDifficulty, ulong challengeBlockNum)
        {
            // pre-validate hash
            if (hash[hash.Length - 1] != 0 || hash[hash.Length - 2] != 0)
            {
                return (0, null);
            }

            IxiNumber hashDifficulty = SigningSolution.hashToDifficulty(hash);

            if (hashDifficulty < solvingDifficulty)
            {
                return (hashDifficulty, null);
            }

            // Changed and iterated Nonce
            Byte[] nonceCopy = GC.AllocateUninitializedArray<Byte>(nonceLen);
            challengeWithNonce.AsSpan(challengeWithNonce.Length - nonceLen).CopyTo(nonceCopy);

            if(hashDifficulty < solvingDifficulty) return (hashDifficulty, null);

            this.toalFoundShares++;
            // Wir sollten diesen part durch eine Warteschlange lösen, um den mining process vom submit process zu trennen (Bessere hashRate)
            {
                Boolean result = this.ApiClient.SubmitSigningSolution(challengeBlockNum, nonceCopy, this.ApiClientParameters).GetAwaiter().GetResult();
                if (result) {
                    acceptedShares++;
                    solvingDifficulty = hashDifficulty;
                }
                else
                {
                    redjectedShares++;
                    //TODO Generate Komplete new nonce
                }
            }

            return (hashDifficulty, null);
        }


        private SigningChallenge? Work;

        public SigningChallenge? GetWork()
        {
            return this.Work;
        }

        private void UpdateActiveBlock()
        {
            try
            {
                SigningChallenge? signingChallenge = this.ApiClient.GetSigningChallenge(this.ApiClientParameters).GetAwaiter().GetResult();
                if (signingChallenge != null && signingChallenge.BlockHeight != this.currentBlockHeight)
                {
                    this.Work = signingChallenge!;
                    this.currentBlockHeight = this.Work.BlockHeight;
                    this.solvingDifficulty = 0;
                }
            }
            catch (HttpRequestException ex)
            {
                
                Console.WriteLine("[Miner]: {0} - {1}", ex.Message, ex.StatusCode);
                currentBlockHeight = 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Miner]: {0}", ex.Message);
                Console.WriteLine("[Miner]: {0}", ex.ToString());
                currentBlockHeight = 0;
            }

            if (solvingDifficulty < 0)
            {
                Console.WriteLine("[Miner]: Solving difficulty is negative.");
                currentBlockHeight = 0;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void IncreaseNonce(byte[] challenge, int nonceLength)
        {
            bool inc_next = true;
            int length = challenge.Length;
            int headerLength = length - nonceLength;
            for (int pos = length - 1; inc_next && pos > headerLength; pos--)
            {
                if (challenge[pos] < 0xFF)
                {
                    inc_next = false;
                    challenge[pos]++;
                }
                else
                {
                    challenge[pos] = 0;
                }
            }
        }

        private byte[] RandomNonce(int length)
        {
            byte[] nonce = new byte[length];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(nonce);
            return nonce;
        }

    }
}
