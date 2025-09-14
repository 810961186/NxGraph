// Chinese comments
namespace NxFSM.LowCode.Api.Logic
{
    /// <summary>
    /// 计算上下文，用于在状态机执行期间存储数据。
    /// </summary>
    public class CalculationContext
    {
        /// <summary>
        /// 操作数 A
        /// </summary>
        public double OperandA { get; set; }

        /// <summary>
        /// 操作数 B
        /// </summary>
        public double OperandB { get; set; }

        /// <summary>
        /// 计算结果
        /// </summary>
        public double Result { get; set; }
    }
}
