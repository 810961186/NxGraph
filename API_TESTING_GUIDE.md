# API 测试指南

本指南提供了如何测试低代码 Web API 的说明。

## 先决条件

-   一个正在运行的 `NxFSM.LowCode.Api` 服务实例。
-   一个像 `curl` 这样的命令行工具。

## 测试加法运算

以下 `curl` 命令向 `/execute` 端点发送请求以执行加法运算。该操作的逻辑在 `graph` 对象中定义，输入数据在 `context` 对象中提供。

完整的请求负载位于 `NxFSM.LowCode.Api/request_payload.json` 文件中。

### `curl` 命令

```bash
curl -X POST http://localhost:5000/execute \
-H "Content-Type: application/json" \
-d @NxFSM.LowCode.Api/request_payload.json
```

**注意：** 端口 `5000` 是一个占位符。请将其替换为应用程序正在运行的实际端口。您可以在项目的启动设置或应用程序启动时的控制台输出中找到此信息。

### 预期响应

成功的请求将返回 `200 OK` 状态码，响应正文中包含更新后的 `CalculationContext`。`result` 属性将包含 `operandA` 和 `operandB` 的和。

```json
{
  "operandA": 10,
  "operandB": 5,
  "result": 15
}
```

## 其他运算

要测试其他运算（减法、乘法、除法），您可以修改 `request_payload.json` 文件中 `graph` 对象内第二个节点的 `logic` 属性。

例如，对于减法：

```json
...
      {
        "$type": "txt",
        "index": 1,
        "name": "Subtract",
        "logic": "{\"operation\": \"subtract\"}"
      }
...
```
