using AppDevCoursework.Models;

namespace AppDevCoursework.Services;

public sealed class AuthService
{
    private readonly List<UserCredential> _credentials =
    [
        new UserCredential("Test", "Test", "Test", "Instructor")
    ];

    public bool IsAuthenticated => CurrentUser is not null;

    public UserCredential? CurrentUser { get; private set; }

    public event Action? AuthStateChanged;

    public bool Login(string username, string password)
    {
        var trimmedUser = username.Trim();
        var match = _credentials.FirstOrDefault(c =>
            string.Equals(c.Username, trimmedUser, StringComparison.Ordinal) &&
            string.Equals(c.Password, password, StringComparison.Ordinal));

        if (match is null)
        {
            return false;
        }

        CurrentUser = match;
        AuthStateChanged?.Invoke();
        return true;
    }

    public void Logout()
    {
        if (CurrentUser is null)
        {
            return;
        }

        CurrentUser = null;
        AuthStateChanged?.Invoke();
    }
}
