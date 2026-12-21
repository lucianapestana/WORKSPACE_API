namespace WorkSpace.Application.Exceptions;

public sealed class AccessDeniedException : Exception
{
    public AccessDeniedException() : base("You are not allowed to perform this operation.")
    {
    }
}
