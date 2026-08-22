namespace Delta
{

    using Delta.Crypto;
    using Delta.JsonRpc;

    class Program
    {

        public static bool noStart = false;

        public static bool forceShutdown = false;

        public static void Main(string[] args)
        {

            Console.WriteLine("Delta Miner v{0}", MinerConfig.version);
            Console.WriteLine();


            string engineId = "auto";
            string arguments = "";
            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--help":
                        {
                            Console.WriteLine("[Miner]: Delta.IxianMiner.exe <arguments>");
                            Console.WriteLine("[Miner]: Arguments:");
                            Console.WriteLine("[Miner]:  --host <rpcHost>              The Node or Pool Address ( http://localhost:8081 )");
                            Console.WriteLine("[Miner]:  --user <rpcUser>              ");
                            Console.WriteLine("[Miner]:  --pass <rpcpass>              ");
                            Console.WriteLine("[Miner]:  --wallet <walletAddress>      Your Ixian Wallet Address.                       Not Used on Direct Node Mining");
                            Console.WriteLine("[Miner]:  --worker <workerName>         Worker Name, something like: rig-01.             Not Used on Direct Node Mining");
                            Console.WriteLine("[Miner]:  --threads <cpuThreads>        On how many CPU Core's the miner should use.     0 for Auto Dectect, Default: 0");
                            Console.WriteLine("[Miner]:  --engine <hashEngine>         Wich Hash Engine to use.                         auto for automatic selection");
                            Console.WriteLine("[Miner]:                                 bouncycastle for the BouncyCastle engine    ");
                            Console.WriteLine("[Miner]:                                 dotnet for the dotnet engine                ");
                            Console.WriteLine("[Miner]:");
                            Console.WriteLine("[Miner]: Mining on 2 CPU Core's on a Local Setup IxianDLT without API User and Password running on default Port 8081:");
                            Console.WriteLine("[Miner]:  Delta.IxianMiner.exe --host http://localhost:8081 --threads 2");
                            Console.WriteLine("[Miner]:");
                            Console.WriteLine("[Miner]: Mining on a Local Setup IxianDLT with API User and Password running on default Port 8081:");
                            Console.WriteLine("[Miner]:  Delta.IxianMiner.exe --host http://localhost:8081 --user <username> --pass <password>");
                            Console.WriteLine("[Miner]:");
                            Console.WriteLine("[Miner]: Mining on a Ixian PoCW Mining Pool:");
                            Console.WriteLine("[Miner]:  Delta.IxianMiner.exe --host https://pool.tld --wallet <walletAddress> --worker <workerName>");
                            Console.WriteLine("[Miner]:");
                            Console.WriteLine("[Miner]: Mining on a Ixian PoCW Mining Pool with API Username and Password:");
                            Console.WriteLine("[Miner]:  Delta.IxianMiner.exe --host https://pool.tld --user <username> --pass <password> --worker <workerName>");
                            noStart = true;
                        }
                        break;

                    case "--host":
                        {
                            if (args.Length < i + 1)
                            {
                                Console.WriteLine("[Miner]: Can't get JsonRpc Host argument. --host <rpcHost>");
                            }
                            else
                            {
                                i++;
                                MinerConfig.RpcHost = args[i];
                            }
                        }
                        break;
                    case "--user":
                        {
                            if (args.Length < i + 1)
                            {
                                Console.WriteLine("[Miner]: Can't get JsonRpc User argument. --user <rpcUser>");
                            }
                            else
                            {
                                i++;
                                MinerConfig.RpcUser = args[i];
                            }
                        }
                        break;
                    case "--pass":
                        {
                            if (args.Length < i + 1)
                            {
                                Console.WriteLine("[Miner]: Can't get JsonRpc Password argument. --pass <rpcPass>");
                            }
                            else
                            {
                                i++;
                                MinerConfig.RpcPass = args[i];
                            }
                        }
                        break;

                    case "--wallet":
                        {
                            if (args.Length < i + 1)
                            {
                                Console.WriteLine("[Miner]: Can't read wallet argument. --wallet <walletaddress>");
                            }
                            else
                            {
                                i++;
                                MinerConfig.wallet = args[i];
                                Console.WriteLine("[Miner]: Wallet: {0}", MinerConfig.wallet);
                            }
                        }
                        break;
                    case "--worker":
                        {
                            if (args.Length < i + 1)
                            {
                                Console.WriteLine("[Miner]: Can't get worker argument. --worker <workerName>");
                            }
                            else
                            {
                                i++;
                                MinerConfig.workername = args[i];
                                Console.WriteLine("[Miner]: Worker: {0}", MinerConfig.workername);
                            }
                        }
                        break;
                    case "--threads":
                        {
                            if (args.Length < i + 1)
                            {
                                Console.WriteLine("[Miner]: Can't get threads argument. --threads <cpuThreads>");
                            }
                            else
                            {
                                i++;
                                MinerConfig.CPUThreads = Convert.ToUInt32(args[i]);
                            }
                        }
                        break;
                    case "--engine":
                        {
                            if (args.Length < i + 1)
                            {
                                Console.WriteLine("[Miner]: Can't get engine argument. --engine <hashEngine>");
                            }
                            else
                            {
                                i++;
                                engineId = args[i];
                            }
                        }
                        break;
                    default:
                        {
                            arguments += (i != 0 ? " " : "") + args[i];
                        }
                        break;
                }
            }

            if (!noStart)
            {

                JsonRpcClient apiClient = new JsonRpcClient(MinerConfig.RpcHost, MinerConfig.RpcUser, MinerConfig.RpcPass);

                SelectHashEngine(engineId);

                PoCWMiner miner = new PoCWMiner(apiClient);

                Console.WriteLine("[Miner]: Press Escape, Enter or Ctrl-C to stop the miner");
                Console.CancelKeyPress += delegate (object? sender, ConsoleCancelEventArgs e)
                {
                    if (forceShutdown)
                    {
                        Console.WriteLine("[Miner]: Forced Shutdown");
                        Environment.Exit(0);
                    }
                    e.Cancel = true;
                    forceShutdown = true;
                };

                if (MinerConfig.CPUThreads == 0 || MinerConfig.CPUThreads > Environment.ProcessorCount)
                {
                    MinerConfig.CPUThreads = (UInt32)Environment.ProcessorCount;
                }
                miner.Start(MinerConfig.CPUThreads);


                while (!forceShutdown)
                {
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                        if (keyInfo.Key == ConsoleKey.Enter || keyInfo.Key == ConsoleKey.Escape)
                        {
                            break;
                        }
                    }
                    Thread.Sleep(100);
                }

                miner.Stop();
            }
        }


        private static void SelectHashEngine(string engineId)
        {
            
            Console.WriteLine("[Miner]: Hash Engine: {0}", engineId);
            switch (engineId)
                {

                    case "auto":
                        {
                            Console.WriteLine("[Miner]: Hash Engine: {0}", "auto");
                            SelectHashEngine(Dotnet.IsSupportedPlatform ? Dotnet.Id : BouncyCastle.Id);
                        }
                        break;
                    
                    case Dotnet.Id:
                        {
                            Console.WriteLine("[Miner]: Hash Engine: {0}", Dotnet.Name);
                            CryptoManager.InitCryptoLibrary(new Dotnet());
                        }
                        break;

                    default:
                    case BouncyCastle.Id:
                        {
                            Console.WriteLine("[Miner]: Hash Engine: {0}", BouncyCastle.Name);
                            CryptoManager.InitCryptoLibrary(new BouncyCastle());
                        }
                        break;
                }
        }
    }

}