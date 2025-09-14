// Chinese comments
using NxGraph;
using NxGraph.Fsm;
using System.Threading;
using NxFSM.LowCode.Api.Logic;

namespace NxFSM.LowCode.Api.Logic
{
    /// <summary>
    /// 操作类型
    /// </summary>
    public enum OperationType
    {
        Add,
        Subtract,
        Multiply,
        Divide
    }

    /// <summary>
    /// 算术逻辑，继承自 State<CalculationContext> 以访问代理。
    /// </summary>
    public class ArithmeticLogic : State<CalculationContext>
    {
        /// <summary>
        /// 要执行的操作
        /// </summary>
        public OperationType Operation { get; set; }

        protected override ValueTask<Result> OnRunAsync(CancellationToken ct)
        {
            switch (Operation)
            {
                case OperationType.Add:
                    Agent.Result = Agent.OperandA + Agent.OperandB;
                    break;
                case OperationType.Subtract:
                    Agent.Result = Agent.OperandA - Agent.OperandB;
                    break;
                case OperationType.Multiply:
                    Agent.Result = Agent.OperandA * Agent.OperandB;
                    break;
                case OperationType.Divide:
                    if (Agent.OperandB == 0)
                    {
                        return ResultHelpers.Fail("错误：除以零。");
                    }
                    Agent.Result = Agent.OperandA / Agent.OperandB;
                    break;
                default:
                    return ResultHelpers.Fail($"未知操作: {Operation}");
            }
            return ResultHelpers.Success;
        }
    }
}
