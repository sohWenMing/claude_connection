using System;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json.Linq;

namespace ClaudeAPIBuilder
{
    public partial class ClaudeAPIBuilder
    {
        public static void CallClaudeAPI(string requestJSON, string apiKey, string baseURL,
            out string responseJSON, out int statusCode, out string errorMessage)
        {
            responseJSON = "";
            statusCode = 0;
            errorMessage = "";

            try
            {
                var request = (HttpWebRequest)WebRequest.Create(baseURL);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Headers["x-api-key"] = apiKey;
                request.Headers["anthropic-version"] = "2023-06-01";

                byte[] bodyBytes = Encoding.UTF8.GetBytes(requestJSON);
                request.ContentLength = bodyBytes.Length;

                using (var requestStream = request.GetRequestStream())
                {
                    requestStream.Write(bodyBytes, 0, bodyBytes.Length);
                }

                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    statusCode = (int)response.StatusCode;
                    using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                    {
                        responseJSON = reader.ReadToEnd();
                    }
                }
            }
            catch (WebException wex)
            {
                if (wex.Response is HttpWebResponse errorResponse)
                {
                    statusCode = (int)errorResponse.StatusCode;
                    using (var reader = new StreamReader(errorResponse.GetResponseStream(), Encoding.UTF8))
                    {
                        responseJSON = reader.ReadToEnd();
                    }
                    try
                    {
                        var errorObj = JObject.Parse(responseJSON);
                        errorMessage = errorObj["error"]?["message"]?.ToString()
                            ?? $"HTTP {statusCode}";
                    }
                    catch
                    {
                        errorMessage = $"HTTP {statusCode}";
                    }
                }
                else
                {
                    errorMessage = wex.Message;
                }
            }
            catch (Exception ex)
            {
                statusCode = 0;
                errorMessage = ex.InnerException?.Message ?? ex.Message;
            }
        }
    }
}
