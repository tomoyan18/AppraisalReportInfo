using AppraisalReportInfoApp.Models.Request;
using AppraisalReportInfoApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppraisalReportInfoApp.Batch
{
    public class AppraisalBatch : ConsoleAppBase
    {

        public readonly AppraisalApiClient _api;

        public AppraisalBatch(AppraisalApiClient api)
        {
            _api = api;
        }


        public async Task<int> Output(
            [Option("year", "価格時点")] string year,
            [Option("area", "都道府県コード")] string area,
            [Option("division", "用途区分")] string division,
            [Option("outdir", "出力先パス")] string path)
        {


            Directory.CreateDirectory(path);

            var req = new AppraisalRequestModel
            {
                Year = year,
                Area = area,
                Division = division
            };

            var data = await _api.GetAppraisalResponse(req);

            if (data == null || data.Status != "OK" || data.Data == null || data.Data.Count == 0)
            {
                Console.WriteLine("取得できたデータがありません。");
                return 0;
            }

            Console.WriteLine("APIからデータを取得しました。");
            Console.WriteLine("CSVファイルを出力します。");

            var file = Path.Combine(path, $"Appraisal_{year}_{area}_{division}.csv");

            CsvWriter.Write(file, data.Data);

            Console.WriteLine("CSVファイルの出力が完了しました。");

            return 0;

        }
    }
}
