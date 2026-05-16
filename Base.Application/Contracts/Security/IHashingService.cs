namespace Base.Application.Contracts.Security;

public interface IHashingService
{
    string Hash(string input);
    bool Verify(string input, string hash);
}
