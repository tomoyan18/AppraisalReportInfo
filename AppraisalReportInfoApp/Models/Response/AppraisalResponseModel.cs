using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppraisalReportInfoApp.Models.Response
{
    public class AppraisalResponseModel
    {

        /// <summary>
        /// ステータス
        /// </summary>
        public string? Status { get; set; }

        /// <summary>
        /// API返却データ
        /// </summary>
        public List<ResponseItems> Data { get; set; }

    }
}
