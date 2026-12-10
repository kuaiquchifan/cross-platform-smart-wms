// 用户
public class User
{
    public long Id { get; set; } // 用户 ID
    public string UserName { get; set; } = string.Empty; // 用户名
    public string PasswordHash { get; set; } = string.Empty; // 密码哈希值
    public string? DisplayName { get; set; } // 显示名称
    public string? Email { get; set; } // 电子邮箱
    public string? PhoneNumber { get; set; }
    public bool IsEnabled { get; set; } = true; // 是否启用
    public DateTimeOffset CreatedAt { get; set; } // 创建时间
    public DateTimeOffset? LastLoginAt { get; set; } // 最后登录时间

    public ICollection<UserRole> UserRoles { get; set; } = []; // 用户角色关联
}

// 角色
public class Role
{
    public long Id { get; set; } // 角色 ID
    public string Code { get; set; } = string.Empty; // 角色编码
    public string Name { get; set; } = string.Empty; // 角色名称

    public ICollection<UserRole> UserRoles { get; set; } = []; // 用户角色关联
}

// 用户与角色的关联
public class UserRole
{
    public long UserId { get; set; } // 用户 ID
    public User User { get; set; } = null!; // 用户
    public long RoleId { get; set; } // 角色 ID
    public Role Role { get; set; } = null!; // 角色
}