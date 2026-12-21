namespace WorkSpace.Application.Abstractions.Security;

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string passwordHash, string password);
}
