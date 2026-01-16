using Microsoft.AspNetCore.Http;
using RentCarServer.Application.Services;
using System.Security.Claims;

namespace RentCarServer.Infrastructure.Services;
internal sealed class ClaimContext(
    IHttpContextAccessor httpContextAccessor) : IClaimContext
{
    public Guid GetBranchId()
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext is null)
            throw new ArgumentNullException("Context bilgisi bulunamadı");
        var claims = httpContext.User.Claims;
        string? branchId = claims.FirstOrDefault(i => i.Type == "branchId")?.Value;
        if (branchId is null)
            new ArgumentNullException("Şube bilgisi bulunamadı");
        try
        {
            Guid id = Guid.Parse(branchId!);
            return id;
        }
        catch (Exception)
        {
            throw new ArgumentException("Şube ID uygun formatta değil");
        }
    }

    public string GetRoleName()
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext is null)
            throw new ArgumentNullException("Context bilgisi bulunamadı");
        var claims = httpContext.User.Claims;
        string? roleName = claims.FirstOrDefault(i => i.Type == ClaimTypes.Role)?.Value;
        if (roleName is null)
            throw new ArgumentNullException("Rol bilgisi bulunamadı");

        return roleName;
    }

    public Guid GetUserId()
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext is null)
            throw new ArgumentNullException("Context bilgisi bulunamadı");
        var claims = httpContext.User.Claims;
        string? userId = claims.FirstOrDefault(i => i.Type == ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
            new ArgumentNullException("Kullanıcı bilgisi bulunamadı");
        try
        {
            Guid id = Guid.Parse(userId!);
            return id;
        }
        catch (Exception)
        {
            throw new ArgumentException("Kullanıcı ID uygun formatta değil");
        }
    }
}
