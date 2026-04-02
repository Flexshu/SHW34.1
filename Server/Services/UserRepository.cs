using Server.Models;

namespace Server.Services;

public class UserRepository
{
    private readonly List<User> _users = new();

    public User? FindByEmail(string email) =>
        _users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public User? FindByUsername(string username) =>
        _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

    public User? FindByEmailAndToken(string email, string token) =>
        _users.FirstOrDefault(u =>
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
            u.EmailConfirmationToken == token);

    public void Add(User user) => _users.Add(user);

    public void Remove(User user) => _users.Remove(user);

    public void Update(User user)
    {
        int idx = _users.FindIndex(u => u.Id == user.Id);
        if (idx >= 0) _users[idx] = user;
    }

    public IReadOnlyList<User> GetAll() => _users.AsReadOnly();
}