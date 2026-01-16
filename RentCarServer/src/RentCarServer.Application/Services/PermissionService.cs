using RentCarServer.Application.Behaviors;
using System.Reflection;

namespace RentCarServer.Application.Services;
public sealed class PermissionService
{
    public List<string> GetAll()
    {
        var permissions = new HashSet<string>();

        permissions.Add("dashboard:view");

        var assembly = Assembly.GetExecutingAssembly();

        var types = assembly.GetTypes();

        foreach(var type in types)
        {
            var permissionAtr = type.GetCustomAttribute<PermissionAttribute>();
            
            if (permissionAtr is not null && !string.IsNullOrEmpty(permissionAtr.Permission))
            {
                permissions.Add(permissionAtr.Permission);
            }
        }

        return permissions.ToList();
    }
}
