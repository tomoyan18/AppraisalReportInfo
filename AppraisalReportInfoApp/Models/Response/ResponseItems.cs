using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AppraisalReportInfoApp.Models.Response
{
    public class ResponseItems
    {
        /// <summary>
        /// 価格時点
        /// </summary>
        [DisplayName("価格時点")]
        [JsonPropertyName("価格時点")]
        public string? PriceDate { get; set; }
        

        /// <summary>
        /// 標準地番号　市区町村コード　県コード
        /// </summary>
        [DisplayName("標準地番号 都道府県県コード")]
        [JsonPropertyName("標準地番号 市区町村コード 県コード")]
        public string? PrefectureCode { get; set; }


        /// <summary>
        /// 標準地番号　市区町村コード　市区町村コード
        /// </summary>
        [DisplayName("標準地番号 市区町村コード")]
        [JsonPropertyName("標準地番号 市区町村コード 市区町村コード")]
        public string? CityCode { get; set; }


        /// <summary>
        /// 標準地番号　地域名
        /// </summary>
        [DisplayName("標準地番号 地域名")]
        [JsonPropertyName("標準地番号 地域名")]
        public string? RegionName { get; set; }

        
        /// <summary>
        /// 標準地番号　用途区分コード
        /// </summary>
        [DisplayName("標準地番号 用途区分コード")]
        [JsonPropertyName("標準地番号 用途区分")]
        public string? LandUseCode { get; set; }


        /// <summary>
        /// 標準地番号　連番
        /// </summary>
        [DisplayName("標準地番号 連番")]
        [JsonPropertyName("標準地番号 連番")]
        public string? SerialNumber { get; set; }


        /// <summary>
        /// 1㎡当たりの価格
        /// </summary>
        [DisplayName("1㎡当たりの価格")]
        [JsonPropertyName("1㎡当たりの価格")]
        public string? PricePerSquareMeter { get; set; }


        /// <summary>
        /// 路線価　年
        /// </summary>
        [DisplayName("路線価　年")]
        [JsonPropertyName("路線価 年")]
        public string? RoadPriceYear { get; set; }


        /// <summary>
        /// 路線価　相続税路線価
        /// </summary>
        [DisplayName("路線価　相続税路線価")]
        [JsonPropertyName("路線価 相続税路線価")]
        public string? RoadPriceInheritance { get; set; }


        /// <summary>
        /// 路線価　倍率
        /// </summary>
        [DisplayName("路線価　倍率")]
        [JsonPropertyName("路線価 倍率")]
        public string? RoadPriceMultiplier { get; set; }


        /// <summary>
        /// 路線価　倍率種別
        /// </summary>
        [DisplayName("路線価　倍率種別")]
        [JsonPropertyName("路線価 倍率種別")]
        public string? RoadPriceMultiplierType { get; set; }


        /// <summary>
        /// 標準地　所在地　所在地番
        /// </summary>
        [DisplayName("標準地　所在地　所在地番")]
        [JsonPropertyName("標準地 所在地 所在地番")]
        public string? LandAddressNumber { get; set; }


        /// <summary>
        /// 標準地　所在地　住居表示
        /// </summary>
        [DisplayName("標準地　所在地　住居表示")]
        [JsonPropertyName("標準地 所在地 住居表示")]
        public string? LandAddressDisplay { get; set; }


        /// <summary>
        /// 標準地　所在地　仮換地番号
        /// </summary>
        [DisplayName("標準地　所在地　仮換地番号")]
        [JsonPropertyName("標準地 所在地 仮換地番号")]
        public string? LandAddressTemporaryLotNo { get; set; }


        /// <summary>
        /// 標準地　地積　地積
        /// </summary>
        [DisplayName("標準地　地積　地積")]
        [JsonPropertyName("標準地 地積 地積")]
        public string? LandArea { get; set; }


        /// <summary>
        /// 標準地　地積　内私道分
        /// </summary>
        [DisplayName("標準地　地積　内私道分")]
        [JsonPropertyName("標準地 地積 内私道分")]
        public string? LandAreaPrivateRoad { get; set; }


        /// <summary>
        /// 標準値　形状　形状
        /// </summary>
        [DisplayName("標準値　形状　形状")]
        [JsonPropertyName("標準地 形状 形状")]
        public string? LandShape { get; set; }


        /// <summary>
        /// 標準地　形状　形状比　間口
        /// </summary>
        [DisplayName("標準地　形状　形状比　間口")]
        [JsonPropertyName("標準地 形状 形状比 間口")]
        public string? FrontageRatio { get; set; }


        /// <summary>
        /// 標準地　形状　形状比　奥行
        /// </summary>
        [DisplayName("標準地　形状　形状比　奥行")]
        [JsonPropertyName("標準地 形状 形状比 奥行")]
        public string? DepthRatio { get; set; }


        /// <summary>
        /// 標準地　形状　方位
        /// </summary>
        [DisplayName("標準地　形状　方位")]
        [JsonPropertyName("標準地 形状 方位")]
        public string? Orientation { get; set; }


        /// <summary>
        /// 標準地　形状　平坦
        /// </summary>
        [DisplayName("標準地　形状　平坦")]
        [JsonPropertyName("標準地 形状 平坦")]
        public string? IsFlat { get; set; }


        /// <summary>
        /// 標準地　形状　傾斜度
        /// </summary>
        [DisplayName("標準地　形状　傾斜度")]
        [JsonPropertyName("標準地 形状 傾斜度")]
        public string? Slope { get; set; }


        /// <summary>
        /// 標準地　土地利用の現況　現況
        /// </summary>
        [DisplayName("標準地　土地利用の現況　現況")]
        [JsonPropertyName("標準地 土地利用の現況 現況")]
        public string? CurrentLandUse { get; set; }


        /// <summary>
        /// 標準地　土地利用の現況　構造コード
        /// </summary>
        [DisplayName("標準地　土地利用の現況　構造コード")]
        [JsonPropertyName("標準地 土地利用の現況 構造")]
        public string? StructureCode { get; set; }


        /// <summary>
        /// 標準地　土地利用の現況　地上階数
        /// </summary>
        [DisplayName("標準地　土地利用の現況　地上階数")]
        [JsonPropertyName("標準地 土地利用の現況 地上階数")]
        public string? AboveGroundFloors { get; set; }


        /// <summary>
        /// 標準地　土地利用の現況　地下階数
        /// </summary>
        [DisplayName("標準地　土地利用の現況　地下階数")]
        [JsonPropertyName("標準地 土地利用の現況 地下階数")]
        public string? UndergroundFloors { get; set; }


        /// <summary>
        /// 標準地　周辺の利用状況
        /// </summary>
        [DisplayName("標準地　周辺の利用状況")]
        [JsonPropertyName("標準地 周辺の利用状況")]
        public string? SurroundingUse { get; set; }


        /// <summary>
        /// 標準地　接面道路の状況　前面道路　方位
        /// </summary>
        [DisplayName("標準地　接面道路の状況　前面道路　方位")]
        [JsonPropertyName("標準地 接面道路の状況 前面道路 方位")]
        public string? FrontRoadOrientation { get; set; }


        /// <summary>
        /// 標準地　接面道路の状況　前面道路　駅前区分
        /// </summary>
        [DisplayName("標準地　接面道路の状況　前面道路　駅前区分")]
        [JsonPropertyName("標準地 接面道路の状況 前面道路 駅前区分")]
        public string? FrontRoadStationArea { get; set; }


        /// <summary>
        /// 標準地　接面道路の状況　前面道路　高低位置
        /// </summary>
        [DisplayName("標準地　接面道路の状況　前面道路　高低位置")]
        [JsonPropertyName("標準地 接面道路の状況 前面道路 高低位置")]
        public string? FrontRoadHeight { get; set; }


        /// <summary>
        /// 標準地　接面道路の状況　前面道路　道路幅員
        /// </summary>
        [DisplayName("標準地　接面道路の状況　前面道路　道路幅員")]
        [JsonPropertyName("標準地 接面道路の状況 前面道路 道路幅員")]
        public string? FrontRoadWidth { get; set; }

        /// <summary>
        /// 標準地　接面道路の状況　前面道路　舗装状況
        /// </summary>
        [DisplayName("標準地　接面道路の状況　前面道路　舗装状況")]
        [JsonPropertyName("標準地 接面道路の状況 前面道路 舗装状況")]
        public string? FrontRoadPaved { get; set; }


        /// <summary>
        /// 標準地　接面道路の状況　前面道路　道路種別
        /// </summary>
        [DisplayName("標準地　接面道路の状況　前面道路　道路種別")]
        [JsonPropertyName("標準地 接面道路の状況 前面道路 道路種別")]
        public string? FrontRoadType { get; set; }


        /// <summary>
        /// 標準地　接面道路の状況　側道方位
        /// </summary>
        [DisplayName("標準地　接面道路の状況　側道方位")]
        [JsonPropertyName("標準地 接面道路の状況 側道方位")]
        public string? SideRoadOrientation { get; set; }


        /// <summary>
        /// 標準地 接面道路の状況 側道等接面状況
        /// </summary>
        [DisplayName("標準地 接面道路の状況 側道等接面状況")]
        [JsonPropertyName("標準地 接面道路の状況 側道等接面状況")]
        public string? SideRoadConnection { get; set; }


        /// <summary>
        /// 標準地　供給処理施設　水道
        /// </summary>
        [DisplayName("標準地　供給処理施設　水道")]
        [JsonPropertyName("標準地 供給処理施設 水道")]
        public string? WaterSupply { get; set; }


        /// <summary>
        /// 標準地　供給処理施設　ガス
        /// </summary>
        [DisplayName("標準地　供給処理施設　ガス")]
        [JsonPropertyName("標準地 供給処理施設 ガス")]
        public string? GasSupply { get; set; }


        /// <summary>
        /// 標準地　供給処理施設　下水道	
        /// </summary>
        [DisplayName("標準地　供給処理施設　下水道")]
        [JsonPropertyName("標準地 供給処理施設 下水道")]
        public string? Sewerage { get; set; }


        /// <summary>
        /// 標準地　交通施設の状況　交通施設
        /// </summary>
        [DisplayName("標準地　交通施設の状況　交通施設")]
        [JsonPropertyName("標準地 交通施設の状況 交通施設")]
        public string? TransportFacility { get; set; }


        /// <summary>
        /// 標準地　交通施設の状況　距離
        /// </summary>
        [DisplayName("標準地　交通施設の状況　距離")]
        [JsonPropertyName("標準地 交通施設の状況 距離")]
        public string? TransportDistance { get; set; }


        /// <summary>
        /// 標準地　交通施設の状況　近接区分
        /// </summary>
        [DisplayName("標準地　交通施設の状況　近接区分")]
        [JsonPropertyName("標準地 交通施設の状況 近接区分")]
        public string? TransportProximity { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　区域区分
        /// </summary>
        [DisplayName("標準地　法令上の規制等　区域区分")]
        [JsonPropertyName("標準地 法令上の規制等 区域区分")]
        public string? RegulationZone { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　用途地域
        /// </summary>
        [DisplayName("標準地　法令上の規制等　用途地域")]
        [JsonPropertyName("標準地 法令上の規制等 用途地域")]
        public string? Zoning { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　指定建蔽率
        /// </summary>
        [DisplayName("標準地　法令上の規制等　指定建蔽率")]
        [JsonPropertyName("標準地 法令上の規制等 指定建ぺい率")]
        public string? BuildingCoverageRatio { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　指定容積率
        /// </summary>
        [DisplayName("標準地　法令上の規制等　指定容積率")]
        [JsonPropertyName("標準地 法令上の規制等 指定容積率")]
        public string? FloorAreaRatio { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　防火地域
        /// </summary>
        [DisplayName("標準地　法令上の規制等　防火地域")]
        [JsonPropertyName("標準地 法令上の規制等 防火地域")]
        public string? FirePreventionArea { get; set; }



        /// <summary>
        /// 標準地　法令上の規制等　森林法
        /// </summary>
        [DisplayName("標準地　法令上の規制等　森林法")]
        [JsonPropertyName("標準地 法令上の規制等 森林法")]
        public string? ForestLaw { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　自然公園法
        /// </summary>
        [DisplayName("標準地　法令上の規制等　自然公園法")]
        [JsonPropertyName("標準地 法令上の規制等 自然公園法")]
        public string? NaturalParkLaw { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　その他　その他地域地区等1
        /// </summary>
        [DisplayName("標準地　法令上の規制等　その他　その他地域地区等1")]
        [JsonPropertyName("標準地 法令上の規制等 その他 その他地域地区等1")]
        public string? OtherDistrict1 { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　その他　その他地域地区等2
        /// </summary>
        [DisplayName("標準地　法令上の規制等　その他　その他地域地区等2")]
        [JsonPropertyName("標準地 法令上の規制等 その他 その他地域地区等2")]
        public string? OtherDistrict2 { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　その他　その他地域地区等3
        /// </summary>
        [DisplayName("標準地　法令上の規制等　その他　その他地域地区等3")]
        [JsonPropertyName("標準地 法令上の規制等 その他 その他地域地区等3")]
        public string? OtherDistrict3 { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　その他　高度地区1　種
        /// </summary>
        [DisplayName("標準地　法令上の規制等　その他　高度地区1　種")]
        [JsonPropertyName("標準地 法令上の規制等 その他 高度地区1 種")]
        public string? HeightDistrict1Type { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　その他　高度地区1　高度区分
        /// </summary>
        [DisplayName("標準地　法令上の規制等　その他　高度地区1　高度区分")]
        [JsonPropertyName("標準地 法令上の規制等 その他 高度地区1 高度区分")]
        public string? HeightDistrict1Category { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　その他　高度地区1　高度
        /// </summary>
        [DisplayName("標準地　法令上の規制等　その他　高度地区1　高度")]
        [JsonPropertyName("標準地 法令上の規制等 その他 高度地区1 高度")]
        public string? HeightDistrict1Height { get; set; }



        /// <summary>
        /// 標準地　法令上の規制等　その他　高度地区2　種
        /// </summary>
        [DisplayName("標準地　法令上の規制等　その他　高度地区2　種")]
        [JsonPropertyName("標準地 法令上の規制等 その他 高度地区2 種")]
        public string? HeightDistrict2Type { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　その他　高度地区2　高度区分
        /// </summary>
        [DisplayName("標準地　法令上の規制等　その他　高度地区2　高度区分")]
        [JsonPropertyName("標準地 法令上の規制等 その他 高度地区2 高度区分")]
        public string? HeightDistrict2Category { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　その他　高度地区2　高度
        /// </summary>
        [DisplayName("標準地　法令上の規制等　その他　高度地区2　高度")]
        [JsonPropertyName("標準地 法令上の規制等 その他 高度地区2 高度")]
        public string? HeightDistrict2Height { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　その他　基準建蔽率
        /// </summary>
        [DisplayName("標準地　法令上の規制等　その他　基準建蔽率")]
        [JsonPropertyName("標準地 法令上の規制等 その他 基準建ぺい率")]
        public string? BaseBuildingCoverageRatio { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　その他　基準容積率
        /// </summary>
        [DisplayName("標準地　法令上の規制等　その他　基準容積率")]
        [JsonPropertyName("標準地 法令上の規制等 その他 基準容積率")]
        public string? BaseFloorAreaRatio { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　自然環境等コード1
        /// </summary>
        [DisplayName("標準地　法令上の規制等　自然環境等コード1")]
        [JsonPropertyName("標準地 法令上の規制等 自然環境等コード1")]
        public string? NaturalEnvironmentCode1 { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　自然環境等コード2
        /// </summary>
        [DisplayName("標準地　法令上の規制等　自然環境等コード2")]
        [JsonPropertyName("標準地 法令上の規制等 自然環境等コード2")]
        public string? NaturalEnvironmentCode2 { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　自然環境等コード3
        /// </summary>
        [DisplayName("標準地　法令上の規制等　自然環境等コード3")]
        [JsonPropertyName("標準地 法令上の規制等 自然環境等コード3")]
        public string? NaturalEnvironmentCode3 { get; set; }


        /// <summary>
        /// 標準地　法令上の規制等　自然環境等文言
        /// </summary>
        [DisplayName("標準地　法令上の規制等　自然環境等文言")]
        [JsonPropertyName("標準地 法令上の規制等 自然環境等文言")]
        public string? NaturalEnvironmentText { get; set; }


        /// <summary>
        /// 鑑定評価手法の適用 取引事例比較法比準価格
        /// </summary>
        [DisplayName("鑑定評価手法の適用 取引事例比較法比準価格")]
        [JsonPropertyName("鑑定評価手法の適用 取引事例比較法比準価格")]
        public string? ComparisonApproachPrice { get; set; }


        /// <summary>
        /// 鑑定評価手法の適用 控除法　控除後価格
        /// </summary>
        [DisplayName("鑑定評価手法の適用 控除法　控除後価格")]
        [JsonPropertyName("鑑定評価手法の適用 控除法 控除後価格")]
        public string? DeductionPrice { get; set; }


        /// <summary>
        /// 鑑定評価手法の適用 収益還元法 収益価格
        /// </summary>
        [DisplayName("鑑定評価手法の適用 収益還元法 収益価格")]
        [JsonPropertyName("鑑定評価手法の適用 収益還元法 収益価格")]
        public string? IncomeApproachPrice { get; set; }


        /// <summary>
        /// 鑑定評価手法の適用 原価法 積算価格
        /// </summary>
        [DisplayName("鑑定評価手法の適用 原価法 積算価格")]
        [JsonPropertyName("鑑定評価手法の適用 原価法 積算価格")]
        public string? CostApproachPrice { get; set; }


        /// <summary>
        /// 鑑定評価手法の適用 開発法 開発法による価格
        /// </summary>
        [DisplayName("鑑定評価手法の適用 開発法 開発法による価格")]
        [JsonPropertyName("鑑定評価手法の適用 開発法 開発法による価格")]
        public string? DevelopmentApproachPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例a 取引価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例a 取引価格")]
        [JsonPropertyName("比準価格算定内訳事例a 取引価格")]
        public string? ComparableATransactionPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例a 推定価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例a 推定価格")]
        [JsonPropertyName("比準価格算定内訳事例a 推定価格")]
        public string? ComparableAEstimatedPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例a 標準価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例a 標準価格")]
        [JsonPropertyName("比準価格算定内訳事例a 標準価格")]
        public string? ComparableAStandardPrice { get; set; }



        /// <summary>
        /// 比準価格算定内訳事例a 査定価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例a 査定価格")]
        [JsonPropertyName("比準価格算定内訳事例a 査定価格")]
        public string? ComparableAAssessedPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例b 取引価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例b 取引価格")]
        [JsonPropertyName("比準価格算定内訳事例b 取引価格")]
        public string? ComparableBTransactionPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例b 推定価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例b 推定価格")]
        [JsonPropertyName("比準価格算定内訳事例b 推定価格")]
        public string? ComparableBEstimatedPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例b 標準価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例b 標準価格")]
        [JsonPropertyName("比準価格算定内訳事例b 標準価格")]
        public string? ComparableBStandardPrice { get; set; }



        /// <summary>
        /// 比準価格算定内訳事例b 査定価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例b 査定価格")]
        [JsonPropertyName("比準価格算定内訳事例b 査定価格")]
        public string? ComparableBAssessedPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例c 取引価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例c 取引価格")]
        [JsonPropertyName("比準価格算定内訳事例c 取引価格")]
        public string? ComparableCTransactionPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例c 推定価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例c 推定価格")]
        [JsonPropertyName("比準価格算定内訳事例c 推定価格")]
        public string? ComparableCEstimatedPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例c 標準価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例c 標準価格")]
        [JsonPropertyName("比準価格算定内訳事例c 標準価格")]
        public string? ComparableCStandardPrice { get; set; }



        /// <summary>
        /// 比準価格算定内訳事例c 査定価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例c 査定価格")]
        [JsonPropertyName("比準価格算定内訳事例c 査定価格")]
        public string? ComparableCAssessedPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例d 取引価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例d 取引価格")]
        [JsonPropertyName("比準価格算定内訳事例d 取引価格")]
        public string? ComparableDTransactionPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例d 推定価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例d 推定価格")]
        [JsonPropertyName("比準価格算定内訳事例d 推定価格")]
        public string? ComparableDEstimatedPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例d 標準価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例d 標準価格")]
        [JsonPropertyName("比準価格算定内訳事例d 標準価格")]
        public string? ComparableDStandardPrice { get; set; }



        /// <summary>
        /// 比準価格算定内訳事例d 査定価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例d 査定価格")]
        [JsonPropertyName("比準価格算定内訳事例d 査定価格")]
        public string? ComparableDAssessedPrice { get; set; }



        /// <summary>
        /// 比準価格算定内訳事例e 取引価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例e 取引価格")]
        [JsonPropertyName("比準価格算定内訳事例e 取引価格")]
        public string? ComparableETransactionPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例e 推定価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例e 推定価格")]
        [JsonPropertyName("比準価格算定内訳事例e 推定価格")]
        public string? ComparableEEstimatedPrice { get; set; }


        /// <summary>
        /// 比準価格算定内訳事例e 標準価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例e 標準価格")]
        [JsonPropertyName("比準価格算定内訳事例e 標準価格")]
        public string? ComparableEStandardPrice { get; set; }



        /// <summary>
        /// 比準価格算定内訳事例e 査定価格
        /// </summary>
        [DisplayName("比準価格算定内訳事例e 査定価格")]
        [JsonPropertyName("比準価格算定内訳事例e 査定価格")]
        public string? ComparableEAssessedPrice { get; set; }


        /// <summary>
        /// 積算価格算定内訳素地の取得価格
        /// </summary>
        [DisplayName("積算価格算定内訳素地の取得価格")]
        [JsonPropertyName("積算価格算定内訳素地の取得価格")]
        public string? AcquisitionCost { get; set; }


        /// <summary>
        /// 積算価格算定内訳造成工事費
        /// </summary>
        [DisplayName("積算価格算定内訳造成工事費")]
        [JsonPropertyName("積算価格算定内訳造成工事費")]
        public string? ConstructionCost { get; set; }


        /// <summary>
        /// 積算価格算定内訳再調達原価
        /// </summary>
        [DisplayName("積算価格算定内訳再調達原価")]
        [JsonPropertyName("積算価格算定内訳再調達原価")]
        public string? ReplacementCost { get; set; }


        /// <summary>
        /// 収益価格算定内訳総収益
        /// </summary>
        [DisplayName("収益価格算定内訳総収益")]
        [JsonPropertyName("収益価格算定内訳総収益")]
        public string? TotalRevenue { get; set; }


        /// <summary>
        /// 収益価格算定内訳総費用
        /// </summary>
        [DisplayName("収益価格算定内訳総費用")]
        [JsonPropertyName("収益価格算定内訳総費用")]
        public string? TotalCost { get; set; }


        /// <summary>
        /// 収益価格算定内訳純収益
        /// </summary>
        [DisplayName("収益価格算定内訳純収益")]
        [JsonPropertyName("収益価格算定内訳純収益")]
        public string? NetIncome { get; set; }


        /// <summary>
        /// 収益価格算定内訳建物に帰属する純収益
        /// </summary>
        [DisplayName("収益価格算定内訳建物に帰属する純収益")]
        [JsonPropertyName("収益価格算定内訳建物に帰属する純収益")]
        public string? NetIncomeBuilding { get; set; }


        /// <summary>
        /// 収益価格算定内訳土地に帰属する純収益
        /// </summary>
        [DisplayName("収益価格算定内訳土地に帰属する純収益")]
        [JsonPropertyName("収益価格算定内訳土地に帰属する純収益")]
        public string? NetIncomeLand { get; set; }


        /// <summary>
        /// 収益価格算定内訳未収入期間修正後の純収益
        /// </summary>
        [DisplayName("収益価格算定内訳未収入期間修正後の純収益")]
        [JsonPropertyName("収益価格算定内訳未収入期間修正後の純収益")]
        public string? NetIncomeAfterVacancy { get; set; }


        /// <summary>
        /// 収益価格算定内訳還元利回り
        /// </summary>
        [DisplayName("収益価格算定内訳還元利回り")]
        [JsonPropertyName("収益価格算定内訳還元利回り")]
        public string? CapitalizationRate { get; set; }


        /// <summary>
        /// 開発法価格算定内訳 収入の現価の総和
        /// </summary>
        [DisplayName("開発法価格算定内訳 収入の現価の総和")]
        [JsonPropertyName("開発法価格算定内訳 収入の現価の総和")]
        public string? DevelopmentRevenuePresentValue { get; set; }


        /// <summary>
        /// 開発法価格算定内訳 支出の現価の総和
        /// </summary>
        [DisplayName("開発法価格算定内訳 支出の現価の総和")]
        [JsonPropertyName("開発法価格算定内訳 支出の現価の総和")]
        public string? DevelopmentExpensePresentValue { get; set; }



        /// <summary>
        /// 開発法価格算定内訳 投下資本収益率
        /// </summary>
        [DisplayName("開発法価格算定内訳 投下資本収益率")]
        [JsonPropertyName("開発法価格算定内訳 投下資本収益率")]
        public string? DevelopmentCapitalYield { get; set; }


        /// <summary>
        /// 開発法価格算定内訳 販売単価(住宅)
        /// </summary>
        [DisplayName("開発法価格算定内訳 販売単価(住宅)")]
        [JsonPropertyName("開発法価格算定内訳 販売単価(住宅)")]
        public string? SaleUnitPrice { get; set; }


        /// <summary>
        /// 開発法価格算定内訳 分譲可能床面積
        /// </summary>
        [DisplayName("開発法価格算定内訳 分譲可能床面積")]
        [JsonPropertyName("開発法価格算定内訳 分譲可能床面積")]
        public string? DevelopableFloorArea { get; set; }


        /// <summary>
        /// 開発法価格算定内訳 建築工事費
        /// </summary>
        [DisplayName("開発法価格算定内訳 建築工事費")]
        [JsonPropertyName("開発法価格算定内訳 建築工事費")]
        public string? BuildingConstructionCost { get; set; }


        /// <summary>
        /// 開発法価格算定内訳 延床面積
        /// </summary>
        [DisplayName("開発法価格算定内訳 延床面積")]
        [JsonPropertyName("開発法価格算定内訳 延床面積")]
        public string? TotalFloorArea { get; set; }


        /// <summary>
        /// 公示価格
        /// </summary>
        [DisplayName("公示価格")]
        [JsonPropertyName("公示価格")]
        public string? PublicLandPrice { get; set; }


        /// <summary>
        /// 変動率
        /// </summary>
        [DisplayName("変動率")]
        [JsonPropertyName("変動率")]
        public string? PriceChangeRate { get; set; }


        /// <summary>
        /// 緯度
        /// </summary>
        [DisplayName("緯度")]
        [JsonPropertyName("位置座標 緯度")]
        public string? Latitude { get; set; }


        /// <summary>
        /// 経度
        /// </summary>
        [DisplayName("経度")]
        [JsonPropertyName("位置座標 経度")]
        public string? Longitude { get; set; }


    }
}
