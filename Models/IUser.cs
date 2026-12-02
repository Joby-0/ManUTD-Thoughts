namespace Models;

public interface IUser
{
    int Id { get; set; }
    string UserName { get; set; }
    string PasswordHash { get; set; }
    string Email { get; set; }

    bool CanWrite { get; set; }

    UserRolesEnum UserRole { get; set; }

}

public enum UserRolesEnum{Guest, User, Admin}