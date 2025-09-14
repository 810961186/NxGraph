// Chinese comments
using Microsoft.AspNetCore.Mvc;
using NxFSM.LowCode.Api.Logic;
using NxGraph.Serialization;
using NxGraph.Fsm;
using NxGraph.Graphs;
using System.Text.Json;
using System.IO;
using System.Threading.Tasks;

namespace NxFSM.LowCode.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ExecuteController : ControllerBase
    {
        /// <summary>
        /// 执行请求，包含图定义和上下文
        /// </summary>
        public class ExecutionRequest
        {
            /// <summary>
            /// 图的JSON定义
            /// </summary>
            public JsonElement Graph { get; set; }

            /// <summary>
            /// 计算上下文
            /// </summary>
            public CalculationContext Context { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ExecutionRequest request)
        {
            try
            {
                // 1. 使用我们的自定义编解码器创建序列化器
                var codec = new ArithmeticLogicCodec();
                var serializer = new GraphSerializer(codec);

                // 2. 从请求中反序列化图
                var graphJson = request.Graph.GetRawText();
                using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(graphJson));
                Graph graph = await serializer.FromJsonAsync(stream);

                // 3. 创建并执行状态机
                StateMachine<CalculationContext> fsm = graph.ToStateMachine<CalculationContext>();
                fsm.SetAgent(request.Context); // 设置代理

                Result result = await fsm.ExecuteAsync();

                // 4. 返回结果
                if (result.IsSuccess)
                {
                    return Ok(request.Context);
                }
                else
                {
                    return BadRequest(new { message = "状态机执行失败。", error = result.ErrorMessage });
                }
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "服务器内部错误。", error = ex.Message });
            }
        }
    }
}
