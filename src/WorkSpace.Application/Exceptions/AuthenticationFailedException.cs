namespace WorkSpace.Application.Exceptions;

public sealed class AuthenticationFailedException : Exception
{
    public AuthenticationFailedException() : base("The email or password is incorrect.")
    {
    }
}
