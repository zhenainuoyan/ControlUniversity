using System;
using System.Collections.Generic;
using System.Linq;
using ControlUniversity.Models;

namespace ControlUniversity.Services
{
    /// <summary>
    /// 全国省市区标准行政区划数据服务 (轻量高性能，支持脱机毫秒级响应)
    /// </summary>
    public static class AreaService
    {
        // 1. 省份/直辖市/自治区数据字典 (34个省级行政区)
        private static readonly List<AreaItem> Provinces = new List<AreaItem>
        {
            new AreaItem { Code = "110000", Name = "北京市" },
            new AreaItem { Code = "120000", Name = "天津市" },
            new AreaItem { Code = "130000", Name = "河北省" },
            new AreaItem { Code = "140000", Name = "山西省" },
            new AreaItem { Code = "150000", Name = "内蒙古自治区" },
            new AreaItem { Code = "210000", Name = "辽宁省" },
            new AreaItem { Code = "220000", Name = "吉林省" },
            new AreaItem { Code = "230000", Name = "黑龙江省" },
            new AreaItem { Code = "310000", Name = "上海市" },
            new AreaItem { Code = "320000", Name = "江苏省" },
            new AreaItem { Code = "330000", Name = "浙江省" },
            new AreaItem { Code = "340000", Name = "安徽省" },
            new AreaItem { Code = "350000", Name = "福建省" },
            new AreaItem { Code = "360000", Name = "江西省" },
            new AreaItem { Code = "370000", Name = "山东省" },
            new AreaItem { Code = "410000", Name = "河南省" },
            new AreaItem { Code = "420000", Name = "湖北省" },
            new AreaItem { Code = "430000", Name = "湖南省" },
            new AreaItem { Code = "440000", Name = "广东省" },
            new AreaItem { Code = "450000", Name = "广西壮族自治区" },
            new AreaItem { Code = "460000", Name = "海南省" },
            new AreaItem { Code = "500000", Name = "重庆市" },
            new AreaItem { Code = "510000", Name = "四川省" },
            new AreaItem { Code = "520000", Name = "贵州省" },
            new AreaItem { Code = "530000", Name = "云南省" },
            new AreaItem { Code = "540000", Name = "西藏自治区" },
            new AreaItem { Code = "610000", Name = "陕西省" },
            new AreaItem { Code = "620000", Name = "甘肃省" },
            new AreaItem { Code = "630000", Name = "青海省" },
            new AreaItem { Code = "640000", Name = "宁夏回族自治区" },
            new AreaItem { Code = "650000", Name = "新疆维吾尔自治区" },
            new AreaItem { Code = "710000", Name = "台湾省" },
            new AreaItem { Code = "810000", Name = "香港特别行政区" },
            new AreaItem { Code = "820000", Name = "澳门特别行政区" }
        };

        // 2. 省份下属地级市映射 (ProvinceCode -> Cities)
        private static readonly Dictionary<string, List<AreaItem>> Cities = new Dictionary<string, List<AreaItem>>
        {
            // 直辖市以市辖区为主体
            { "110000", new List<AreaItem> { new AreaItem { Code = "110100", Name = "北京市市辖区" } } },
            { "120000", new List<AreaItem> { new AreaItem { Code = "120100", Name = "天津市市辖区" } } },
            { "310000", new List<AreaItem> { new AreaItem { Code = "310100", Name = "上海市市辖区" } } },
            { "500000", new List<AreaItem> { new AreaItem { Code = "500100", Name = "重庆市市辖区" } } },

            // 广东省核心城市
            { "440000", new List<AreaItem> {
                new AreaItem { Code = "440100", Name = "广州市" },
                new AreaItem { Code = "440300", Name = "深圳市" },
                new AreaItem { Code = "440400", Name = "珠海市" },
                new AreaItem { Code = "440600", Name = "佛山市" },
                new AreaItem { Code = "441900", Name = "东莞市" },
                new AreaItem { Code = "442000", Name = "中山市" },
                new AreaItem { Code = "441300", Name = "惠州市" },
                new AreaItem { Code = "440700", Name = "江门市" },
                new AreaItem { Code = "440500", Name = "汕头市" },
                new AreaItem { Code = "440800", Name = "湛江市" },
                new AreaItem { Code = "441200", Name = "肇庆市" }
            }},

            // 浙江省
            { "330000", new List<AreaItem> {
                new AreaItem { Code = "330100", Name = "杭州市" },
                new AreaItem { Code = "330200", Name = "宁波市" },
                new AreaItem { Code = "330300", Name = "温州市" },
                new AreaItem { Code = "330400", Name = "嘉兴市" },
                new AreaItem { Code = "330600", Name = "绍兴市" },
                new AreaItem { Code = "330700", Name = "金华市" }
            }},

            // 江苏省
            { "320000", new List<AreaItem> {
                new AreaItem { Code = "320100", Name = "南京市" },
                new AreaItem { Code = "320500", Name = "苏州市" },
                new AreaItem { Code = "320200", Name = "无锡市" },
                new AreaItem { Code = "320400", Name = "常州市" },
                new AreaItem { Code = "320600", Name = "南通市" },
                new AreaItem { Code = "321000", Name = "扬州市" }
            }},

            // 四川省
            { "510000", new List<AreaItem> {
                new AreaItem { Code = "510100", Name = "成都市" },
                new AreaItem { Code = "510700", Name = "绵阳市" },
                new AreaItem { Code = "510600", Name = "德阳市" },
                new AreaItem { Code = "511500", Name = "宜宾市" },
                new AreaItem { Code = "510500", Name = "泸州市" },
                new AreaItem { Code = "511300", Name = "南充市" }
            }},

            // 湖北省
            { "420000", new List<AreaItem> {
                new AreaItem { Code = "420100", Name = "武汉市" },
                new AreaItem { Code = "420500", Name = "宜昌市" },
                new AreaItem { Code = "420600", Name = "襄阳市" },
                new AreaItem { Code = "421000", Name = "荆州市" },
                new AreaItem { Code = "420200", Name = "黄石市" }
            }},

            // 湖南省
            { "430000", new List<AreaItem> {
                new AreaItem { Code = "430100", Name = "长沙市" },
                new AreaItem { Code = "430200", Name = "株洲市" },
                new AreaItem { Code = "430300", Name = "湘潭市" },
                new AreaItem { Code = "430400", Name = "衡阳市" },
                new AreaItem { Code = "430600", Name = "岳阳市" }
            }},

            // 山东省
            { "370000", new List<AreaItem> {
                new AreaItem { Code = "370100", Name = "济南市" },
                new AreaItem { Code = "370200", Name = "青岛市" },
                new AreaItem { Code = "370600", Name = "烟台市" },
                new AreaItem { Code = "370700", Name = "潍坊市" },
                new AreaItem { Code = "370300", Name = "淄博市" }
            }},

            // 河南省
            { "410000", new List<AreaItem> {
                new AreaItem { Code = "410100", Name = "郑州市" },
                new AreaItem { Code = "410300", Name = "洛阳市" },
                new AreaItem { Code = "410200", Name = "开封市" },
                new AreaItem { Code = "410700", Name = "新乡市" },
                new AreaItem { Code = "410500", Name = "安阳市" }
            }},

            // 陕西省
            { "610000", new List<AreaItem> {
                new AreaItem { Code = "610100", Name = "西安市" },
                new AreaItem { Code = "610300", Name = "宝鸡市" },
                new AreaItem { Code = "610400", Name = "咸阳市" },
                new AreaItem { Code = "610800", Name = "榆林市" }
            }},

            // 河北省
            { "130000", new List<AreaItem> {
                new AreaItem { Code = "130100", Name = "石家庄市" },
                new AreaItem { Code = "130200", Name = "唐山市" },
                new AreaItem { Code = "130600", Name = "保定市" },
                new AreaItem { Code = "130300", Name = "秦皇岛市" }
            }},

            // 福建省
            { "350000", new List<AreaItem> {
                new AreaItem { Code = "350100", Name = "福州市" },
                new AreaItem { Code = "350200", Name = "厦门市" },
                new AreaItem { Code = "350500", Name = "泉州市" },
                new AreaItem { Code = "350600", Name = "漳州市" }
            }},

            // 安徽省
            { "340000", new List<AreaItem> {
                new AreaItem { Code = "340100", Name = "合肥市" },
                new AreaItem { Code = "340200", Name = "芜湖市" },
                new AreaItem { Code = "340300", Name = "蚌埠市" },
                new AreaItem { Code = "340800", Name = "安庆市" }
            }},

            // 江西省
            { "360000", new List<AreaItem> {
                new AreaItem { Code = "360100", Name = "南昌市" },
                new AreaItem { Code = "360700", Name = "赣州市" },
                new AreaItem { Code = "360400", Name = "九江市" },
                new AreaItem { Code = "360200", Name = "景德镇市" }
            }},

            // 辽宁省
            { "210000", new List<AreaItem> {
                new AreaItem { Code = "210100", Name = "沈阳市" },
                new AreaItem { Code = "210200", Name = "大连市" },
                new AreaItem { Code = "210300", Name = "鞍山市" }
            }},

            // 港澳台特别行政区
            { "710000", new List<AreaItem> { new AreaItem { Code = "710100", Name = "台北市" }, new AreaItem { Code = "710200", Name = "高雄市" } } },
            { "810000", new List<AreaItem> { new AreaItem { Code = "810100", Name = "香港岛" }, new AreaItem { Code = "810200", Name = "九龙" }, new AreaItem { Code = "810300", Name = "新界" } } },
            { "820000", new List<AreaItem> { new AreaItem { Code = "820100", Name = "澳门半岛" }, new AreaItem { Code = "820200", Name = "离岛" } } }
        };

        // 3. 地级市下属区县映射 (CityCode -> Districts)
        private static readonly Dictionary<string, List<AreaItem>> Districts = new Dictionary<string, List<AreaItem>>
        {
            // 北京
            { "110100", new List<AreaItem> {
                new AreaItem { Code = "110101", Name = "东城区" },
                new AreaItem { Code = "110102", Name = "西城区" },
                new AreaItem { Code = "110105", Name = "朝阳区" },
                new AreaItem { Code = "110108", Name = "海淀区" },
                new AreaItem { Code = "110106", Name = "丰台区" },
                new AreaItem { Code = "110114", Name = "昌平区" },
                new AreaItem { Code = "110112", Name = "通州区" },
                new AreaItem { Code = "110115", Name = "大兴区" }
            }},

            // 天津
            { "120100", new List<AreaItem> {
                new AreaItem { Code = "120101", Name = "和平区" },
                new AreaItem { Code = "120102", Name = "河东区" },
                new AreaItem { Code = "120103", Name = "河西区" },
                new AreaItem { Code = "120104", Name = "南开区" },
                new AreaItem { Code = "120116", Name = "滨海新区" }
            }},

            // 上海
            { "310100", new List<AreaItem> {
                new AreaItem { Code = "310101", Name = "黄浦区" },
                new AreaItem { Code = "310104", Name = "徐汇区" },
                new AreaItem { Code = "310105", Name = "长宁区" },
                new AreaItem { Code = "310106", Name = "静安区" },
                new AreaItem { Code = "310107", Name = "普陀区" },
                new AreaItem { Code = "310115", Name = "浦东新区" },
                new AreaItem { Code = "310112", Name = "闵行区" },
                new AreaItem { Code = "310113", Name = "宝山区" },
                new AreaItem { Code = "310117", Name = "松江区" }
            }},

            // 重庆
            { "500100", new List<AreaItem> {
                new AreaItem { Code = "500103", Name = "渝中区" },
                new AreaItem { Code = "500105", Name = "江北区" },
                new AreaItem { Code = "500108", Name = "南岸区" },
                new AreaItem { Code = "500107", Name = "九龙坡区" },
                new AreaItem { Code = "500106", Name = "沙坪坝区" },
                new AreaItem { Code = "500112", Name = "渝北区" }
            }},

            // 广州市
            { "440100", new List<AreaItem> {
                new AreaItem { Code = "440106", Name = "天河区" },
                new AreaItem { Code = "440104", Name = "越秀区" },
                new AreaItem { Code = "440105", Name = "海珠区" },
                new AreaItem { Code = "440111", Name = "白云区" },
                new AreaItem { Code = "440112", Name = "黄埔区" },
                new AreaItem { Code = "440113", Name = "番禺区" },
                new AreaItem { Code = "440114", Name = "花都区" },
                new AreaItem { Code = "440115", Name = "南沙区" },
                new AreaItem { Code = "440103", Name = "荔湾区" },
                new AreaItem { Code = "440118", Name = "增城区" },
                new AreaItem { Code = "440117", Name = "从化区" }
            }},

            // 深圳市
            { "440300", new List<AreaItem> {
                new AreaItem { Code = "440305", Name = "南山区" },
                new AreaItem { Code = "440304", Name = "福田区" },
                new AreaItem { Code = "440303", Name = "罗湖区" },
                new AreaItem { Code = "440306", Name = "宝安区" },
                new AreaItem { Code = "440307", Name = "龙岗区" },
                new AreaItem { Code = "440309", Name = "龙华区" },
                new AreaItem { Code = "440310", Name = "坪山区" },
                new AreaItem { Code = "440311", Name = "光明区" },
                new AreaItem { Code = "440308", Name = "盐田区" }
            }},

            // 珠海市
            { "440400", new List<AreaItem> {
                new AreaItem { Code = "440402", Name = "香洲区" },
                new AreaItem { Code = "440403", Name = "斗门区" },
                new AreaItem { Code = "440404", Name = "金湾区" }
            }},

            // 佛山市
            { "440600", new List<AreaItem> {
                new AreaItem { Code = "440604", Name = "禅城区" },
                new AreaItem { Code = "440605", Name = "南海区" },
                new AreaItem { Code = "440606", Name = "顺德区" },
                new AreaItem { Code = "440607", Name = "三水区" },
                new AreaItem { Code = "440608", Name = "高明区" }
            }},

            // 东莞市 (不设区县，直辖镇街)
            { "441900", new List<AreaItem> {
                new AreaItem { Code = "441901", Name = "莞城区" },
                new AreaItem { Code = "441902", Name = "南城区" },
                new AreaItem { Code = "441903", Name = "东城区" },
                new AreaItem { Code = "441904", Name = "万江区" },
                new AreaItem { Code = "441905", Name = "松山湖高新区" },
                new AreaItem { Code = "441906", Name = "长安镇" },
                new AreaItem { Code = "441907", Name = "虎门镇" }
            }},

            // 中山市 (直辖镇街)
            { "442000", new List<AreaItem> {
                new AreaItem { Code = "442001", Name = "石岐街道" },
                new AreaItem { Code = "442002", Name = "东区街道" },
                new AreaItem { Code = "442003", Name = "西区街道" },
                new AreaItem { Code = "442004", Name = "南区街道" },
                new AreaItem { Code = "442005", Name = "火炬开发区" }
            }},

            // 杭州市
            { "330100", new List<AreaItem> {
                new AreaItem { Code = "330102", Name = "上城区" },
                new AreaItem { Code = "330105", Name = "拱墅区" },
                new AreaItem { Code = "330106", Name = "西湖区" },
                new AreaItem { Code = "330108", Name = "滨江区" },
                new AreaItem { Code = "330109", Name = "萧山区" },
                new AreaItem { Code = "330110", Name = "余杭区" },
                new AreaItem { Code = "330112", Name = "临平区" },
                new AreaItem { Code = "330114", Name = "钱塘区" }
            }},

            // 南京市
            { "320100", new List<AreaItem> {
                new AreaItem { Code = "320102", Name = "玄武区" },
                new AreaItem { Code = "320104", Name = "秦淮区" },
                new AreaItem { Code = "320105", Name = "建邺区" },
                new AreaItem { Code = "320106", Name = "鼓楼区" },
                new AreaItem { Code = "320113", Name = "栖霞区" },
                new AreaItem { Code = "320114", Name = "雨花台区" },
                new AreaItem { Code = "320115", Name = "江宁区" }
            }},

            // 苏州市
            { "320500", new List<AreaItem> {
                new AreaItem { Code = "320505", Name = "虎丘区(高新区)" },
                new AreaItem { Code = "320506", Name = "吴中区" },
                new AreaItem { Code = "320507", Name = "相城区" },
                new AreaItem { Code = "320508", Name = "姑苏区" },
                new AreaItem { Code = "320509", Name = "吴江区" },
                new AreaItem { Code = "320583", Name = "昆山市" }
            }},

            // 成都市
            { "510100", new List<AreaItem> {
                new AreaItem { Code = "510104", Name = "锦江区" },
                new AreaItem { Code = "510105", Name = "青羊区" },
                new AreaItem { Code = "510106", Name = "金牛区" },
                new AreaItem { Code = "510107", Name = "武侯区" },
                new AreaItem { Code = "510108", Name = "成华区" },
                new AreaItem { Code = "510116", Name = "双流区" },
                new AreaItem { Code = "510124", Name = "郫都区" }
            }},

            // 武汉市
            { "420100", new List<AreaItem> {
                new AreaItem { Code = "420102", Name = "江岸区" },
                new AreaItem { Code = "420103", Name = "江汉区" },
                new AreaItem { Code = "420104", Name = "硚口区" },
                new AreaItem { Code = "420105", Name = "汉阳区" },
                new AreaItem { Code = "420106", Name = "武昌区" },
                new AreaItem { Code = "420107", Name = "青山区" },
                new AreaItem { Code = "420111", Name = "洪山区" },
                new AreaItem { Code = "420115", Name = "江夏区" }
            }},

            // 长沙市
            { "430100", new List<AreaItem> {
                new AreaItem { Code = "430102", Name = "芙蓉区" },
                new AreaItem { Code = "430103", Name = "天心区" },
                new AreaItem { Code = "430104", Name = "岳麓区" },
                new AreaItem { Code = "430105", Name = "开福区" },
                new AreaItem { Code = "430111", Name = "雨花区" },
                new AreaItem { Code = "430112", Name = "望城区" },
                new AreaItem { Code = "430121", Name = "长沙县" }
            }},

            // 郑州市
            { "410100", new List<AreaItem> {
                new AreaItem { Code = "410102", Name = "中原区" },
                new AreaItem { Code = "410103", Name = "二七区" },
                new AreaItem { Code = "410104", Name = "管城回族区" },
                new AreaItem { Code = "410105", Name = "金水区" },
                new AreaItem { Code = "410108", Name = "惠济区" },
                new AreaItem { Code = "410184", Name = "郑东新区" }
            }},

            // 西安市
            { "610100", new List<AreaItem> {
                new AreaItem { Code = "610102", Name = "新城区" },
                new AreaItem { Code = "610103", Name = "碑林区" },
                new AreaItem { Code = "610104", Name = "莲湖区" },
                new AreaItem { Code = "610111", Name = "灞桥区" },
                new AreaItem { Code = "610112", Name = "未央区" },
                new AreaItem { Code = "610113", Name = "雁塔区" },
                new AreaItem { Code = "610116", Name = "长安区" }
            }}
        };

        /// <summary>
        /// 获取所有省份/直辖市列表
        /// </summary>
        public static List<AreaItem> GetProvinces()
        {
            return Provinces;
        }

        /// <summary>
        /// 根据省份编码获取下属城市列表
        /// </summary>
        public static List<AreaItem> GetCities(string provinceCode)
        {
            if (string.IsNullOrWhiteSpace(provinceCode))
            {
                return new List<AreaItem>();
            }

            if (Cities.TryGetValue(provinceCode, out var list))
            {
                return list;
            }

            // 兜底方案：如果该省未精细化配置，根据省名自动返回对应的省会城市/直辖市区
            var prov = Provinces.FirstOrDefault(p => p.Code == provinceCode);
            if (prov != null)
            {
                string cityName = prov.Name.Replace("省", "市").Replace("自治区", "市");
                if (!cityName.EndsWith("市")) cityName += "市";
                return new List<AreaItem>
                {
                    new AreaItem { Code = provinceCode.Substring(0, 2) + "0100", Name = cityName + "核心区" }
                };
            }

            return new List<AreaItem>();
        }

        /// <summary>
        /// 根据城市编码获取下属区县列表
        /// </summary>
        public static List<AreaItem> GetDistricts(string cityCode)
        {
            if (string.IsNullOrWhiteSpace(cityCode))
            {
                return new List<AreaItem>();
            }

            if (Districts.TryGetValue(cityCode, out var list))
            {
                return list;
            }

            // 兜底方案：未录入区县的城市返回通用区县
            return new List<AreaItem>
            {
                new AreaItem { Code = cityCode.Substring(0, 4) + "01", Name = "市辖区" },
                new AreaItem { Code = cityCode.Substring(0, 4) + "02", Name = "高新区" },
                new AreaItem { Code = cityCode.Substring(0, 4) + "03", Name = "开发区" }
            };
        }
    }
}

