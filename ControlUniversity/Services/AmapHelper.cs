using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Net.Http;
using System.Threading.Tasks;

namespace ControlUniversity.Services
{
    public class AmapHelper
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        /// <summary>
        /// 调用高德地理编码 API，将中文地址解析为 (Lng, Lat)
        /// </summary>
        public static async Task<(double? Lng, double? Lat)> GetLocationAsync(string address)
        {
            if (string.IsNullOrWhiteSpace(address)) return (null, null);

            string key = ConfigurationManager.AppSettings["AmapWebServiceKey"];
            if (string.IsNullOrWhiteSpace(key)) return (null, null);

            string url = $"https://restapi.amap.com/v3/geocode/geo?address={Uri.EscapeDataString(address)}&key={key}";

            var response = await _httpClient.GetStringAsync(url);
            JObject json = JObject.Parse(response);

            if (json["status"]?.ToString() == "1" && json["geocodes"] is JArray geocodes && geocodes.Count > 0)
            {
                string location = geocodes[0]["location"]?.ToString();
                if (!string.IsNullOrEmpty(location))
                {
                    var parts = location.Split(',');
                    if (parts.Length == 2 &&
                        double.TryParse(parts[0], out double lng) &&
                        double.TryParse(parts[1], out double lat))
                    {
                        return (lng, lat);
                    }
                }
            }
            return (null, null);
        }
    }
}