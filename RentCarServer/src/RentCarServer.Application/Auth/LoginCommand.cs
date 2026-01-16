using FluentValidation;
using GenericRepository;
using RentCarServer.Application.Services;
using RentCarServer.Domain.Users;
using TS.MediatR;
using TS.Result;

namespace RentCarServer.Application.Auth;
public sealed record LoginCommand(
    string EmailOrUserName,
    string Password
    ) : IRequest<Result<LoginCommanResponse>>;

public sealed record LoginCommanResponse
{
    public string? Token { get; set; }
    public string? TFACode { get; set; }
}

public sealed class LoginCommanValidator : AbstractValidator<LoginCommand>
{
    public LoginCommanValidator()
    {
        RuleFor(p => p.EmailOrUserName).NotEmpty().WithMessage("Geçerli bir mail ya da kullanıcı adı giriniz");
        RuleFor(p => p.Password).NotEmpty().WithMessage("Geçerli bir şifre giriniz");
    }
}

public sealed class LoginCommandHandler(
    IUserRepository userRepository,
    IJwtProvider jwtProvider,
    IMailService mailService,
    IUnitOfWork unitOfWork
    ) : IRequestHandler<LoginCommand, Result<LoginCommanResponse>>
{
    public async Task<Result<LoginCommanResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(p => p.Email.Value == request.EmailOrUserName
        || p.UserName.Value == request.EmailOrUserName);

        if (user is null)
            return Result<LoginCommanResponse>.Failure("Kullanıcı adı ya da şifre yanlış");

        var checkPassword = user.VerifyPasswordHash(request.Password);

        if (!checkPassword)
            return Result<LoginCommanResponse>.Failure("Kullanıcı adı ya da şifre yanlış");

        if (!user.TFAStatus.Value)
        {
            var token = await jwtProvider.CreateTokenAsync(user, cancellationToken);
            var response = new LoginCommanResponse() { Token = token };
            return response;
        }
        else
        {
            user.CreateTFACode();
            userRepository.Update(user);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            string to = user.Email.Value;
            string subject = "Giriş Onayı";
            string body = @$"Uygulamaya girmek için aşağıdaki kodu kullanabilirsiniz. Bu kod sadece 5 dakika geçerlidir.<p><h4>{user.TFAConfirmCode!.Value}</h4></p>";

            await mailService.SendAsync(to, subject, body);

            var response = new LoginCommanResponse() { TFACode = user.TFACode!.Value };
            return response;
        }
    }
}
