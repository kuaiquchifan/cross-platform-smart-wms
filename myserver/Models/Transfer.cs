// 库存移库任务
public class TransferTask
{
    public long Id { get; set; } // 任务 ID
    public string TaskNumber { get; set; } = string.Empty; // 任务编号
    public long MaterialId { get; set; } // 物料 ID
    public long FromLocationId { get; set; } // 来源库位 ID
    public long ToLocationId { get; set; } // 目标库位 ID

    public decimal Quantity { get; set; } // 移库数量
    public string Status { get; set; } = "Pending"; // 任务状态
    public long? AssignedUserId { get; set; } // 指派用户 ID
    public DateTimeOffset CreatedAt { get; set; } // 创建时间
    public DateTimeOffset? CompletedAt { get; set; } // 完成时间
}