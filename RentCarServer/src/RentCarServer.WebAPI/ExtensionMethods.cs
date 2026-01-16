using GenericRepository;
using RentCarServer.Application.Services;
using RentCarServer.Domain.Branchs;
using RentCarServer.Domain.Roles;
using RentCarServer.Domain.Shared;
using RentCarServer.Domain.Users;
using RentCarServer.Domain.Users.ValueObjects;

namespace RentCarServer.WebAPI;

public static class ExtensionMethods
{
    public static async Task CreateFirstUser(this WebApplication app)
    {
        using var scoped = app.Services.CreateScope();
        var srv = scoped.ServiceProvider;
        
        var userRepository = srv.GetRequiredService<IUserRepository>();
        var branchRepository = srv.GetRequiredService<IBranchRepository>();
        var roleRepository = srv.GetRequiredService<IRoleRepository>();

        var unitOfWork = scoped.ServiceProvider.GetRequiredService<IUnitOfWork>();

        Branch? branch = await branchRepository.FirstOrDefaultAsync(i => i.Name.Value == "Merkez Şube");
        Role? role = await roleRepository.FirstOrDefaultAsync(i => i.Name.Value == "sys_admin");

        if(branch is null)
        {
            Name name = new("Merkez Şube");
            Address address = new(
                "Bursa",
                "OSMANGAZİ",
                "Osmangazi/Bursa"
                );
            Contact contact = new(
                "5559999999",
                "5559999999",
                "info@rentcar.com"
                );

            branch = new(name,address,contact,true);
            branchRepository.Add(branch);
        }

        if (role is null)
        {
            Name name = new(
                "sys_admin");

            role = new(name,true);
            roleRepository.Add(role);
        }

        if (!(await userRepository.AnyAsync(p => p.UserName.Value == "admin")))
        {
            FirstName firstName = new("Ataberk");
            LastName lastName = new("KAYA");
            Email email = new("ataberk@ataberkkaya.com");
            UserName userName = new("admin");
            Password password = new("1");
            var user = new User(
                firstName,
                lastName,
                email,
                userName,
                password,
                branch.Id,
                role.Id,
                true);

            userRepository.Add(user);
            await unitOfWork.SaveChangesAsync();
        }
    }

    public static async Task CleanRemovedPermissionsFromRoleAsync(this WebApplication app)
    {
        using var scoped = app.Services.CreateScope();
        var srv = scoped.ServiceProvider;
        var service = srv.GetRequiredService<PermissionCleanerService>();
        await service.CleanRemovedPermissionsFromRoles();
    }
}
