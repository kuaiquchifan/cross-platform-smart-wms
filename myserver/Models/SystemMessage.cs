// 系统消息
public class Message
{
    public long Id { get; set; } // 消息 ID
    public string Category { get; set; } = string.Empty; // 消息类别
    public string Title { get; set; } = string.Empty; // 消息标题
    public string Content { get; set; } = string.Empty; // 消息内容
    public string Priority { get; set; } = "Normal"; // 优先级
    public long? SenderUserId { get; set; } // 发送人 ID
    public string? SourceType { get; set; } // 来源业务类型
    public long? SourceId { get; set; } // 来源业务记录 ID
    public DateTimeOffset CreatedAt { get; set; } // 创建时间
    public bool IsPublished { get; set; } = true; // 是否已发布

    public ICollection<UserMessage> Recipients { get; set; } = []; // 消息接收记录
}

// 用户消息接收记录
public class UserMessage
{
    public long Id { get; set; } // 记录 ID
    public long MessageId { get; set; } // 消息 ID
    public long UserId { get; set; } // 接收用户 ID
    public bool IsRead { get; set; } // 是否已读
    public DateTimeOffset? ReadAt { get; set; } // 阅读时间

    public Message Message { get; set; } = null!; // 对应消息
    public User User { get; set; } = null!; // 接收用户
}

// 扫码记录
public class ScanRecord
{
    public long Id { get; set; } // 扫码记录 ID
    public string ScanType { get; set; } = string.Empty; // 扫码类型
    public string Barcode { get; set; } = string.Empty; // 扫描的条码
    public string? SourceType { get; set; } // 来源业务类型
    public long? SourceId { get; set; } // 来源业务记录 ID
    public long? MaterialId { get; set; } // 物料 ID
    public decimal Quantity { get; set; } // 扫码关联数量
    public long OperatorId { get; set; } // 操作人 ID
    public DateTimeOffset ScannedAt { get; set; } // 扫码时间
}

// 操作日志
public class OperationLog
{
    public long Id { get; set; } // 日志 ID
    public long? UserId { get; set; } // 操作用户 ID
    public string OperatorName { get; set; } = string.Empty; // 操作人名称
    public string OperationType { get; set; } = string.Empty; // 操作类型
    public string Description { get; set; } = string.Empty; // 操作描述
    public string? EntityType { get; set; } // 操作对象类型
    public long? EntityId { get; set; } // 操作对象 ID
    public string? IpAddress { get; set; } // 操作来源 IP 地址
    public DateTimeOffset OperationTime { get; set; } // 操作时间
}