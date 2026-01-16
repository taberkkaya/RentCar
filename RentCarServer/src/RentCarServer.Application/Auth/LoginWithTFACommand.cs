using GenericRepository;
using RentCarServer.Application.Services;
using RentCarServer.Domain.Users;
using TS.MediatR;
using TS.Result;

namespace RentCarServer.Application.Auth;
public sealed record LoginWithTFACommand(
    string EmailOrUserName,
    string TFACode,
    string TFAConfirmCode) : IRequest<Result<LoginCommanResponse>>;

internal sealed class LoginWithTFACommandHandler(
    IUserRepository userRepository,
    IJwtProvider jwtProvider,
    IUnitOfWork unitOfWork
    ) : IRequestHandler<LoginWithTFACommand, Result<LoginCommanResponse>>
{
    public async Task<Result<LoginCommanResponse>> Handle(LoginWithTFACommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(p => p.Email.Value == request.EmailOrUserName
        || p.UserName.Value == request.EmailOrUserName);

        if (user is null)
            return Result<LoginCommanResponse>.Failure("Kullanıcı adı ya da şifre yanlış");

        if (user.TFAIsCompleted is null ||
            user.TFAConfirmCode is null ||
            user.TFAExpiresDate is null ||
            user.TFACode is null ||
            user.TFAIsCompleted.Value == true ||
            user.TFAExpiresDate is null || user.TFAExpiresDate.Value < DateTimeOffset.Now ||
            user.TFAConfirmCode.Value != request.TFAConfirmCode ||
            user.TFACode.Value != request.TFACode)
            return Result<LoginCommanResponse>.Failure("TFA kodu geçersiz.");

        user.SetTFACompleted();
        userRepository.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var token = await jwtProvider.CreateTokenAsync(user, cancellationToken);
        var response = new LoginCommanResponse() { Token = token };
        return response;
    }
}

