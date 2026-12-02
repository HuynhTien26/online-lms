using QL_Thi_Trac_Nghiem.BUS;
using QL_Thi_Trac_Nghiem.Web.Components;
using QL_Thi_Trac_Nghiem.DAO;
using QL_Thi_Trac_Nghiem.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<MonBUS>();
builder.Services.AddScoped<PhienDangNhapService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

DataProvider.ConnectionString = @"Data Source=localhost;Initial Catalog=QL_ThiTracNghiem;Integrated Security=True;Encrypt=False";

// Phục vụ file tài liệu học tập (PDF hiển thị trực tiếp, video hỗ trợ tua nhờ Range request).
// Chỉ trả file khi có "vé" hợp lệ do PhienDangNhapService.LinkTaiLieu cấp sau khi đã kiểm tra quyền.
app.MapGet("/tai-lieu/file/{id:int}", (int id, string? ve) =>
{
    if (!PhienDangNhapService.KiemTraVe(id, ve))
        return Results.Text("Bạn không có quyền mở tài liệu này hoặc link đã hết hạn. Vui lòng mở lại từ trang web sau khi đăng nhập.",
                            "text/plain; charset=utf-8", statusCode: StatusCodes.Status403Forbidden);
    var tl = new MonBUS().LayTaiLieu(id);
    if (tl == null) return Results.NotFound();
    if (tl.LaLink) return Results.Redirect(tl.DuongDan);
    string? path = MonBUS.LayDuongDanFile(tl);
    return path == null
        ? Results.NotFound()
        : Results.File(path, MonBUS.LayContentType(tl), enableRangeProcessing: true);
});

try { MyConnection.DamBaoCauTruc(); } catch { /* bỏ qua nếu chưa kết nối được CSDL */ }

app.Run();
