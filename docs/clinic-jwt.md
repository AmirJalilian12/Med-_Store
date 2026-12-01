# ورود مطب با شماره موبایل، رمز و JWT

این راهنما برای توسعهٔ محلی روی Windows PowerShell 5.1 است. ساخت مدیر یک اقدام صریح و جدا از اجرای برنامه است؛ ثبت‌نام عمومی، بازیابی رمز و پیامک فعال نیستند. فرانت مستقل React با قرارداد JWT محلی این راهنما سازگار است.

## ۱. آماده‌سازی بک‌اند

از ریشهٔ `Backend\Store` روی شاخهٔ `feature/clinical-domain` اجرا کن. اگر `dotnet ef --version` هنوز نسخهٔ ۸ نشان می‌دهد، ابزار EF را یک‌بار به‌روزرسانی کن:

```powershell
dotnet tool update --global dotnet-ef --version 9.0.23
```

اگر نصب نیست، به‌جای `update` از `install` استفاده کن. شرط اجرا: SDK سازگار با پروژه و یک **دیتابیس SQL Server آزمایشیِ جداگانه**. اتصال آزمایشی را با تنظیم محلی `ConnectionStrings__DefaultConnection` مشخص کن؛ از دیتابیس واقعی و مدارک اتصال واقعی برای این تست استفاده نکن. دستور `dotnet ef database update` تمام migrationهای اعمال‌نشده، از جمله `AddClinicIdentity`، را روی همان دیتابیس اجرا می‌کند.

```powershell
$env:Database__InitializeOnStartup = 'false'
$env:ClinicalAuth__LocalEnabled = 'true'
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
$env:ClinicalAuth__SigningKey = [Convert]::ToBase64String($bytes)

dotnet ef database update --project Src/Infrastructure --startup-project Src/Web
```

اگر migration خطا داد، قبل از ساخت مدیر رفعش کن. تنظیمات OIDC بیرونی (`ClinicalAuth__Authority` و `ClinicalAuth__Audience`) نباید هم‌زمان فعال باشند. کلید بالا فقط در همین پنجره تنظیم می‌شود؛ آن را چاپ، ارسال یا کامیت نکن. ساخت کلید جدید، JWTهای قبلی را نامعتبر می‌کند. در استقرار کلید پایدار و امن را از secret manager بگیر.

## ۲. ساخت حساب مدیر و اجرای API

در **همان PowerShell**:

```powershell
dotnet run --project Src/Web/Web.csproj --no-launch-profile -- --create-clinic-admin
```

شماره و سپس رمز را دوبار وارد کن. هنگام تایپ رمز چیزی نمایش داده نمی‌شود. رمز باید حداقل ۱۲ کاراکتر و شامل حرف بزرگ، حرف کوچک، رقم و نماد باشد. دستور یک حساب جدید با نقش `clinic_admin` می‌سازد و اگر شماره قبلاً وجود داشته باشد، آن حساب را ارتقا نمی‌دهد. پس از پیام `Clinic administrator created.` اجرا کن:

```powershell
dotnet run --project Src/Web/Web.csproj --no-launch-profile -- --urls http://localhost:5080
```

## ۳. باز کردن پنل

سرور فرانت قبلی را متوقف کن و از ریشهٔ مخزن فرانت React اجرا کن:

```powershell
npm ci
$env:API_URL = 'http://localhost:5080'
npm run dev
```

برای سرو خروجی نهایی به‌جای `npm run dev`، ابتدا `npm run build` و سپس `npm start` را بزن.

در <http://127.0.0.1:5173/#admin> همان شماره و رمز را وارد کن. فرانت با `POST /api/auth/login` وارد می‌شود و JWT را فقط در حافظهٔ تب نگه می‌دارد. خروج، انقضا یا رفرش صفحه نیاز به ورود دوباره دارد. خروج توکن را از حافظهٔ صفحه حذف می‌کند؛ JWT صادرشده تا انقضا در سرور معتبر می‌ماند. حالت `?demo=1` بدون ورود باز می‌شود و ثبت نمی‌کند.

## رفتار و محدوده

- Identity رمز را هش می‌کند. شماره‌ها به `+98…` تبدیل می‌شوند و ممکن است هنوز تأیید نشده باشند. JWT با HS256 و عمر ۱۵ دقیقه صادر می‌شود؛ `sub` شناسهٔ حساب Identity است، نه شمارهٔ موبایل. نقش‌ها از دیتابیس خوانده می‌شوند. حساب یا شماره هیچ پروندهٔ پزشکی را خودکار متصل نمی‌کند.
- حالت محلی API ورود مستقیم است، نه سرویس OAuth/OIDC. حالت OIDC بیرونی قبلی به‌صورت جداگانه حفظ شده است؛ فرم جدید فرانت برای حالت محلی است.
- پنج تلاش ناموفق متوالی حساب را موقتاً قفل می‌کند؛ مسیر ورود محدودیت درخواست در سطح هر نمونهٔ API هم دارد. برای استقرار، HTTPS را در origin عمومی و محدودیت مناسب درخواست را در reverse proxy برقرار کن. Node این بسته فقط سرور توسعهٔ محلی است. ثبت بدنهٔ درخواست یا هدر Authorization را در لاگ پراکسی و API فعال نکن.
