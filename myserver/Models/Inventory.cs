// 库存记录
public class Inventory
{
    public long Id { get; set; } // 库存记录 ID
    public long WarehouseId { get; set; } // 仓库 ID
    public long LocationId { get; set; } // 库位 ID
    public long MaterialId { get; set; } // 物料 ID
    public string? BatchNumber { get; set; } // 批次号
    public string? SerialNumber { get; set; } // 序列号
    public decimal TotalQuantity { get; set; } // 库存总数量
    public decimal AvailableQuantity { get; set; } // 可用数量
    public decimal ReservedQuantity { get; set; } // 预留数量
    public DateOnly? ProductionDate { get; set; } // 生产日期
    public DateOnly? ExpiryDate { get; set; } // 有效期至
    public uint RowVersion { get; set; } // 乐观并发控制版本

    public Warehouse Warehouse { get; set; } = null!; // 所属仓库
    public Location Location { get; set; } = null!; // 所在库位
    public Material Material { get; set; } = null!; // 对应物料
}

// 库存变动流水
public class InventoryTransaction
{
    public long Id { get; set; } // 流水 ID
    public long WarehouseId { get; set; } // 仓库 ID
    public long LocationId { get; set; } // 库位 ID
    public long MaterialId { get; set; } // 物料 ID
    public string Direction { get; set; } = string.Empty; // 库存变动方向
    public string TransactionType { get; set; } = string.Empty; // 变动类型
    public decimal Quantity { get; set; } // 变动数量
    public decimal BeforeQuantity { get; set; } // 变动前数量
    public decimal AfterQuantity { get; set; } // 变动后数量
    public string? SourceType { get; set; } // 来源业务类型
    public long? SourceId { get; set; } // 来源业务记录 ID
    public long OperatorId { get; set; } // 操作人 ID
    public DateTimeOffset OccurredAt { get; set; } // 变动发生时间
}

// 库存预警记录
public class InventoryWarning
{
    public long Id { get; set; } // 预警 ID
    public long WarehouseId { get; set; } // 仓库 ID
    public long? LocationId { get; set; } // 库位 ID
    public long? MaterialId { get; set; } // 物料 ID
    public string WarningType { get; set; } = string.Empty; // 预警类型
    public string Status { get; set; } = "Pending"; // 处理状态
    public string Content { get; set; } = string.Empty; // 预警内容
    public string Priority { get; set; } = "Normal"; // 优先级
    public DateTimeOffset CreatedAt { get; set; } // 创建时间
    public long? HandledByUserId { get; set; } // 处理人 ID
    public DateTimeOffset? HandledAt { get; set; } // 处理时间
}