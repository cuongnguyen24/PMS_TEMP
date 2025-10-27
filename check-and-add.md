# CÁC BƯỚC TIẾP THEO:

## 1. Add .gitignore trước

```bash
git add .gitignore
```

## 2. Kiểm tra xem git sẽ add những file gì

```bash
git status
```

Git sẽ hiển thị danh sách file được add. Hãy xác nhận CHỈ có:

- PMS.sln
- README.md
- PMS/Controllers/BaseController.cs
- PMS/Controllers/HomeController.cs
- PMS/Controllers/LoginController.cs
- PMS/Controllers/TimeKeepingController.cs
- PMS/Services/TimeKeepingService.cs
- PMS/Services/ITimeKeepingService.cs
- PMS/Views/TimeKeeping/
- PMS/Views/Login/
- PMS/Views/Home/
- PMS/Views/Shared/
- PMS/Common/
- PMS/Models/ (chỉ các file cần thiết)
- PMS/Program.cs
- PMS/Startup.cs
- PMS/PMS.csproj
- PMS/wwwroot/
- PMS/appsettings.json
- PMS/appsettings.Development.json
- PMS/Properties/
- PMS/\_ViewImports.cshtml
- PMS/\_ViewStart.cshtml

VÀ KHÔNG CÓ các file như:

- PMS/Controllers/AdvanceSalaryController.cs
- PMS/Views/AdvanceSalary/
- PMS/Services/AdvanceSalaryService.cs
- etc.

## 3. Nếu OK, chạy git add .

```bash
git add .
```

## 4. Kiểm tra lại

```bash
git status
```

## 5. Nếu OK, commit

```bash
git commit -m "Initial commit: Demo version with TimeKeeping + Login features only"
```

## 6. Kết nối với GitHub repo mới

```bash
git remote add origin https://github.com/USERNAME/REPO-NAME.git
```

## 7. Push code lên

```bash
git push -u origin master
```
