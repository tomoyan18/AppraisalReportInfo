using AppraisalReportInfoApp.Models.Request;
using AppraisalReportInfoApp.Models.Response;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AppraisalReportInfoApp.Services
{
    public class AppraisalApiClient
    {

        private readonly HttpClient _client;
        private readonly string _baseUrl;

        public AppraisalApiClient(IConfiguration config)
        {
            var apiConfig = config.GetSection("AppraisalReportInfoApp");

            _baseUrl = apiConfig["BaseUrl"];

            var handler = new HttpClientHandler
            {
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
            };


            _client = new HttpClient(handler);


            foreach(var h in apiConfig.GetSection("Headers").GetChildren())
            {
                _client.DefaultRequestHeaders.Add(h.Key, h.Value);
            }
        }


        public async Task<AppraisalResponseModel> GetAppraisalResponse(AppraisalRequestModel req)
        {
            try
            {

                if(string.IsNullOrEmpty(req.Year) || string.IsNullOrEmpty(req.Area) || string.IsNullOrEmpty(req.Division))
                {
                    throw new Exception($"価格時点・都道府県コード・用途区分のいずれかの値がありません");
                }

                var query = new List<string>
                {
                    $"year={req.Year}",
                    $"area={req.Area}",
                    $"division={req.Division}"
                };

                var url = $"{_baseUrl}/XCT001?{string.Join("&", query)}";

                Console.WriteLine("APIからデータを取得します。");

                var response = await _client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<AppraisalResponseModel>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                )!;
            }
            catch(Exception ex)
            {
                throw new Exception($"APIの呼び出しに失敗しました。Message：{ex}");
            }
        }


    }
}
