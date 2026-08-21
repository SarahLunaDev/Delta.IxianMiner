namespace Delta
{

    using System.Reflection;

    class MinerConfig
    {

        public static String RpcHost = "http://localhost:8081";

        public static String? RpcUser = null;
        
        public static String? RpcPass = null;
        
        public static UInt32 CPUThreads = 0;

        public static String? wallet = null;

        public static string? workername = null;

        public static readonly string version = typeof(PoCWMiner).Assembly!.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;

    }

}
