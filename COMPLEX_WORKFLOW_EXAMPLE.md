# 复杂工作流示例说明

这是一个很好的问题，它涉及到更复杂的逻辑流程。

您描述的场景（两个独立的加法，然后用它们的结果再做一次加法）超出了当前实现的简单 `CalculationContext` 的能力。当前的设计只有一个 `Result` 字段，无法保存多个中间结果。

要实现这个流程，我们需要对系统进行扩展。以下是实现这个流程的一种方式：

### 1. 扩展 `CalculationContext` (计算上下文)

我们需要一个更灵活的上下文来存储多个命名值。我们可以把它从一个固定结构的类，改成一个像字典（Dictionary）一样的数据存储区。

例如，初始上下文可以这样定义：

```json
"context": {
  "a": 5,
  "b": 10,
  "c": 15,
  "d": 20
}
```

### 2. 扩展 `ArithmeticLogic` (算术逻辑)

算术逻辑节点需要被修改，以便可以指定从上下文中的哪个字段读取输入值，以及将结果写入哪个字段。

修改后的逻辑可能看起来像这样：
`"logic": {"operation": "add", "inputAKey": "a", "inputBKey": "b", "outputKey": "result1"}`

### 3. 构建新的 Graph (图/流程)

有了上面这些扩展，我们就可以构建一个图来定义您的三步加法流程：

```json
{
  "graph": {
    "nodes": [
      {
        "index": 0, "name": "Start", "logic": "{}", "$type": "txt"
      },
      {
        "index": 1, "name": "FirstAdd",
        "logic": "{\"operation\": \"add\", \"inputAKey\": \"a\", \"inputBKey\": \"b\", \"outputKey\": \"result1\"}",
        "$type": "txt"
      },
      {
        "index": 2, "name": "SecondAdd",
        "logic": "{\"operation\": \"add\", \"inputAKey\": \"c\", \"inputBKey\": \"d\", \"outputKey\": \"result2\"}",
        "$type": "txt"
      },
      {
        "index": 3, "name": "FinalAdd",
        "logic": "{\"operation\": \"add\", \"inputAKey\": \"result1\", \"inputBKey\": \"result2\", \"outputKey\": \"finalResult\"}",
        "$type": "txt"
      }
    ],
    "transitions": [
      { "destination": 1 },
      { "destination": 2 },
      { "destination": 3 },
      { "destination": -1 }
    ],
    "name": "SequentialAdditionGraph"
  },
  "context": {
    "a": 5,
    "b": 10,
    "c": 15,
    "d": 20
  }
}
```

### 执行流程

1.  **节点1 (FirstAdd)**: 读取 `context.a` (5) 和 `context.b` (10)，执行加法，并将结果 `15` 写入 `context.result1`。
2.  **节点2 (SecondAdd)**: 读取 `context.c` (15) 和 `context.d` (20)，执行加法，并将结果 `35` 写入 `context.result2`。
3.  **节点3 (FinalAdd)**: 读取 `context.result1` (15) 和 `context.result2` (35)，执行加法，并将最终结果 `50` 写入 `context.finalResult`。

最终，API 将返回包含所有这些计算结果的 `context` 对象。

总结来说，通过使数据上下文和逻辑节点更加通用化，我们完全可以支持这样复杂的多步骤工作流。这正是低代码平台的核心思想：通过组合简单的、可配置的构建块来创建复杂的逻辑。
