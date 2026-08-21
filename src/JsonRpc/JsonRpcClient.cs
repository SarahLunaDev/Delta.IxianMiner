
namespace Delta.JsonRpc
{

    using System.Net;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Text.Json.Serialization;

    using Delta.JsonRpc;
    using Delta.JsonRpc.Ixian;
    using Delta.Utils;


    public class JsonRpcClient
    {

        private HttpClient? HttpClient;

        public String ApiEndPoint { get; private set; } = "";

        public String? Username { get; private set; } = null;

        public String? Password { get; private set; } = null;

        public JsonRpcClient(string apiEndPoint, String? username = null, String? password = null)
        {
            this.ApiEndPoint = apiEndPoint;
            this.Username = username;
            this.Password = password;
        }

        private HttpClient GetHttpClient()
        {
            if (this.HttpClient == null)
            {
                this.HttpClient = new HttpClient();
                if (!String.IsNullOrWhiteSpace(this.Username) || String.IsNullOrWhiteSpace(this.Password))
                {
                    this.HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(this.Username + ":" + this.Password)));
                }
            }
            return this.HttpClient;
        }

        //TODO: Umschreiben so das es Exceptions ausgibt. wenn z.b 401 oder so
        public async Task<JsonRpcResponse<TResult>?> GetResponse<TResult>(string uri, Dictionary<String, String>? parameters = null)
        {
            try
            {
                String url = this.ApiEndPoint + uri;
                if (parameters != null && parameters.Count > 0)
                {
                    url += "?";
                    Int16 i = 0;
                    foreach (String key in parameters.Keys)
                    {
                        if (i > 0) url += "&";
                        url += key + "=" + WebUtility.UrlEncode(parameters[key].ToString());
                        i++;
                    }
                }
                
                JsonRpcResponse<TResult>? jsonRpcResponse = null;
                try
                {
                    jsonRpcResponse = JsonRpcResponse<TResult>.GetFromStream(await this.GetHttpClient().GetStreamAsync(url));
                    if (jsonRpcResponse != null && jsonRpcResponse.Error != null)
                    {
                        Console.WriteLine("[ApiClient]: Response With Error");
                        Console.WriteLine("[ApiClient]: {0} - {1}", jsonRpcResponse.Error.Code, jsonRpcResponse.Error.Message);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("[ApiClient]: Exception while parsing. {0}", ex);
                }
                return jsonRpcResponse;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ApiClient]: Exception: {0}", ex);
                throw;
            }
        }
        
        public async Task<SigningChallenge?> GetSigningChallenge(Dictionary<String, String>? parameters = null)
        {
            if (parameters == null)
            {
                parameters = new Dictionary<String, String>();
            }
            
            JsonRpcResponse<SigningChallenge>? response = await this.GetResponse<SigningChallenge>("/getSigningChallenge", parameters);
            if (response != null && response.Error != null)
            {
                Console.WriteLine("[ApiClient]: Response Error: {0} - {0}", response.Error.Code, response.Error.Message);
            }
            
            return response != null ? response.Result : null;
        }

        public async Task<Boolean> SubmitSigningSolution(UInt64 blockNum, byte[] solution, Dictionary<String, String>? parameters = null)
        {
            if (parameters == null)
            {
                parameters = new Dictionary<String, String>();
            }
            parameters.AddOrUpdate("blockHeight", blockNum.ToString());
            parameters.AddOrUpdate("solution", Convert.ToBase64String(solution));
            
            JsonRpcResponse<Boolean?>? response = await this.GetResponse<Boolean?>("/submitsigningsolution", parameters);
            if (response != null && response.Error != null)
            {
                Console.WriteLine("[ApiClient]: Response Error: {0} - {0}", response.Error.Code, response.Error.Message);
            }
            return (response != null && response.Result == true && response.Error == null);
        }

    }

}
