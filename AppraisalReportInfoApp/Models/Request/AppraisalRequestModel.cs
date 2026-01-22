using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppraisalReportInfoApp.Models.Request
{
    public class AppraisalRequestModel
    {
        /// <summary>
        /// 価格時点
        /// 形式はYYYY（数字4桁） YYYY…西暦
        /// ※2021~2025を指定可能（最新年から5年分のみ）
        /// </summary>
        public string Year { get; set; }

        /// <summary>
        /// 都道府県コード
        /// 形式はNN（数字2桁）
        /// NN…都道府県コード
        /// 都道府県コードの詳細は、「5. 都道府県内市区町村一覧取得API」の＜参考＞を参照。
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// 形式はNN（数字2桁）
        /// 00…住宅地
        /// 03…宅地見込地
        /// 05…商業地
        /// 07…準工業地
        /// 09…工業地
        /// 10…調整区域内宅地
        /// 13…現況林地
        /// 20…林地（都道府県地価調査）
        /// </summary>
        public string Division { get; set; }
    }
}
