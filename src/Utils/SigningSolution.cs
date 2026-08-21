namespace Delta.Utils
{
    
    using Delta.Crypto;
    using Delta.JsonRpc.Ixian;
    
    public class SigningSolution
    {
        
        private static readonly IxiNumber maxTargetHash = new IxiNumber(CryptoManager.StringToHash("000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000FFFFFFFFFFFFFF00"));
        
        // Accepts hash in little endian
        public static IxiNumber hashToDifficulty(byte[] hashBytes)
        {
            IxiNumber biHashBytes = new IxiNumber(hashBytes);
            
            if (biHashBytes < 0) return 0;

            if (biHashBytes > maxTargetHash) throw new OverflowException("Hash too large");

            return maxTargetHash / biHashBytes;
        }

    }
    
}