# ghlearning-miniexcel-sample

[![.NET](https://github.com/gordon-hung/ghlearning-miniexcel-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-miniexcel-sample/actions/workflows/dotnet.yml) [![NuGet](https://img.shields.io/nuget/v/MiniExcel.svg)](https://www.nuget.org/packages/MiniExcel) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-miniexcel-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-miniexcel-sample)

[English](README.md) | **繁體中文**

以 **[MiniExcel](https://github.com/mini-software/MiniExcel)** 填入 `.xlsx` 範本來匯出 Excel 的 Web API。它從 [randomuser.me](https://randomuser.me/) 取得隨機使用者，再寫入 `RandomUserTemplates.xlsx`。

## 關於 MiniExcel

MiniExcel 是簡單、高效的 .NET Excel（`.xlsx`）與 CSV 讀寫函式庫。它以串流方式逐列處理，而不是把整個活頁簿載入記憶體（不使用 Open XML SDK 的 DOM），因此記憶體用量低，處理大型檔案時也能避免 OOM。主要功能：

- 以強型別物件或 `dynamic` 查詢／匯入 Excel，支援 LINQ 與延遲載入
- 從物件、Dictionary、`DataTable` 或 `IDataReader` 建立／匯出 Excel
- **以 `{{property}}` 佔位符將資料填入 Excel 範本**（本範例使用此功能）
- 欄位名稱、索引與忽略屬性；支援 CSV；提供非同步 API

完整用法請見 [MiniExcel 官方文件](https://github.com/mini-software/MiniExcel#readme)。本儲存庫原本複製的官方 README 已過時，因此移除。

## 範例流程

```
GET /api/RandomUser/Export?results=10
  → RandomUserRequest（MediatR）
  → RandomUserRequestHandler
      ├─ IRandomUserHttpClient → https://randomuser.me/api/?results=10
      └─ stream.SaveAsByTemplate("Resources/RandomUserTemplates.xlsx", data)
  → RandomUser_{unixTime}.xlsx
```

| 專案 | 職責 |
|---|---|
| `GHLearning.MiniExcelSample.Core` | `RandomUserRequestHandler`（範本填入）、`IRandomUserHttpClient`、`UserInfo`、`.xlsx` 範本 |
| `GHLearning.MiniExcelSample.Repositories` | `RandomUserHttpClient`（具名 `HttpClient` `RandomUserApi`）與 randomuser.me 回應模型 |
| `GHLearning.MiniExcelSample.ApiService` | `RandomUserController`、`Program.cs` |
| `test/*` | Core、Repository 與 API 測試 |

## 端點

| 方法 | 路徑 | 說明 |
|---|---|---|
| `GET` | `/api/RandomUser?results=n` | 以 JSON 回傳 `n` 位隨機使用者（串流 `IAsyncEnumerable`） |
| `GET` | `/api/RandomUser/Export?results=n` | 下載以範本填入 `n` 位隨機使用者的 `.xlsx` 檔 |

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download)。randomuser.me 的網址由 `appsettings.Development.json` 中的 `RandomUserApi` 設定。

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.MiniExcelSample.ApiService
```

測試不會呼叫 randomuser.me：所有請求都由假的 `HttpMessageHandler` 回應。

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
