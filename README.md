# Problem Management

ASP.NET Core 8 / Oracle / Dapper API 與 Vue 3 / Vite 前端的歷史工程實作。尚未驗證為可直接上線的產品。

## 本機開發

- .NET 8 SDK、符合前端 Vite 版本要求的 Node.js、可合法存取的測試 Oracle 資料庫。
- 由 ASP.NET Core 的設定系統提供 `ConnectionStrings:OracleDb`；環境變數名稱是 `ConnectionStrings__OracleDb`。請在本機或部署環境安全設定，不提交實際連線資料。缺少連線設定時，資料庫功能不能使用。
- 從 `backend/prj_ProblemManagement` 執行 `dotnet restore`、`dotnet build`、`dotnet run`。從 `frontend` 執行 `npm ci`、`npm run build` 或 `npm run dev`。以本機實際啟動輸出及 Vite 設定為準。
- `bin/`、`obj/`、`.vs/` 為可重建的本機產物，不應提交。

## 驗收界線

請使用隔離測試資料庫，驗證 API 讀取、寫入、錯誤處理和前後端整合；未完成權限、資料隔離及相依套件安全驗收前，不對外開放。此文件不代表已成功連線或部署。
