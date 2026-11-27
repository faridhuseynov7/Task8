# EfTapshiriqlar — Entity Framework 6 (Windows Forms, .NET Framework 4.8)

## Layihəni işə salmaq üçün addımlar
1. `EfTapshiriqlar.sln` faylını Visual Studio-da açın.
2. Solution üzərində sağ klikləyib **Restore NuGet Packages** seçin (EntityFramework 6.4.4 yüklənəcək).
3. **Tools -> NuGet Package Manager -> Package Manager Console** açın və Tapşırıq 3 (Code First) üçün aşağıdakı əmrləri icra edin:
   ```powershell
   Add-Migration InitialLibrary -ConfigurationTypeName EfTapshiriqlar.Migrations.Library.Configuration
   Update-Database -ConfigurationTypeName EfTapshiriqlar.Migrations.Library.Configuration
   ```
4. `F5` (Start) düyməsi ilə proqramı işə salın.
