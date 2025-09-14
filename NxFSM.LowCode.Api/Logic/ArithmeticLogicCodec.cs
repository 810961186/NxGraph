// Chinese comments
using NxGraph.Graphs;
using NxGraph.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NxFSM.LowCode.Api.Logic
{
    /// <summary>
    /// 用于 ArithmeticLogic 的 ILogicTextCodec 实现。
    /// </summary>
    public class ArithmeticLogicCodec : ILogicTextCodec
    {
        private readonly JsonSerializerOptions _options;

        public ArithmeticLogicCodec()
        {
            _options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
            };
        }

        public ILogic Deserialize(string s)
        {
            // 反序列化 JSON 字符串为 ArithmeticLogic 对象
            return JsonSerializer.Deserialize<ArithmeticLogic>(s, _options) ?? throw new InvalidOperationException("无法反序列化 ArithmeticLogic。");
        }

        public string Serialize(ILogic data)
        {
            // 将 ArithmeticLogic 对象序列化为 JSON 字符串
            return JsonSerializer.Serialize((ArithmeticLogic)data, _options);
        }
    }
}
