// 库存盘点任务
public class StockCountingTask
{
    public long Id { get; set; } // 任务 ID
    public string TaskNumber { get; set; } = string.Empty; // 任务编号
    public long WarehouseId { get; set; } // 仓库 ID
    public string Status { get; set; } = "Pending"; // 任务状态
    public long? AssignedUserId { get; set; } // 指派用户 ID
    public DateTimeOffset CreatedAt { get; set; } // 创建时间
    public DateTimeOffset? CompletedAt { get; set; } // 完成时间

    public ICollection<StockCountingTaskDetail> Details { get; set; } = []; // 盘点明细
}

// 盘点任务明细
public class StockCountingTaskDetail
{
    public long Id { get; set; } // 明细 ID
    public long StockCountingTaskId { get; set; } // 所属盘点任务 ID
    public long LocationId { get; set; } // 库位 ID
    public long MaterialId { get; set; } // 物料 ID

    public decimal BookQuantity { get; set; } // 账面数量
    public decimal ActualQuantity { get; set; } // 实际盘点数量
    public decimal DifferenceQuantity { get; set; } // 盘点差异数量
    public long? CountedByUserId { get; set; } // 盘点人 ID
}