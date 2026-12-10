// 仓库
public class Warehouse
{
    public long Id { get; set; } // 仓库 ID
    public string Code { get; set; } = string.Empty; // 仓库编码
    public string Name { get; set; } = string.Empty; // 仓库名称
    public string? Category { get; set; } // 仓库类别
    public string? Address { get; set; } // 仓库地址
    public bool IsEnabled { get; set; } = true; // 是否启用
    public DateTimeOffset CreatedAt { get; set; } // 创建时间

    public ICollection<Location> Locations { get; set; } = []; // 仓库中的库位
}

// 库位
public class Location
{
    public long Id { get; set; } // 库位 ID
    public long WarehouseId { get; set; } // 所属仓库 ID
    public long? ParentLocationId { get; set; } // 上级库位 ID
    public string Code { get; set; } = string.Empty; // 库位编码
    public string Name { get; set; } = string.Empty; // 库位名称
    public string LocationType { get; set; } = string.Empty; // 库位类型
    public decimal Capacity { get; set; } // 库位容量
    public bool IsEnabled { get; set; } = true; // 是否启用

    public Warehouse Warehouse { get; set; } = null!; // 所属仓库
    public Location? Parent { get; set; } // 上级库位
    public ICollection<Location> Children { get; set; } = []; // 下级库位
    public ICollection<Inventory> Inventories { get; set; } = []; // 库位中的库存
}