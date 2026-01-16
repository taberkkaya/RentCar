using FluentValidation;
using GenericRepository;
using RentCarServer.Application.Behaviors;
using RentCarServer.Domain.Roles;
using RentCarServer.Domain.Shared;
using TS.MediatR;
using TS.Result;

namespace RentCarServer.Application.Roles;

[Permission("role:create")]
public sealed record RoleCreateCommand(string Name, bool isActive) : IRequest<Result<string>>;

public sealed class RoleCreateCommandValidator : AbstractValidator<RoleCreateCommand>
{
    public RoleCreateCommandValidator()
    {
        RuleFor(p => p.Name).NotEmpty().WithMessage("Geçerli bir rol adı giriniz.");
    }
}

internal sealed class RoleCreateCommandHandler(
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<RoleCreateCommand, Result<string>>
{
    public async Task<Result<string>> Handle(RoleCreateCommand request, CancellationToken cancellationToken)
    {
        var nameExist = await roleRepository.AnyAsync(p => p.Name.Value == request.Name, cancellationToken);

        if (nameExist)
            return Result<string>.Failure("Rol adı kullanımda.");

        Name name = new(request.Name);
        Role role = new(name,request.isActive);

        await roleRepository.AddAsync(role, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return "Role başarıyla kaydedildi.";
    }
}
