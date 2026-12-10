// 出库单
public class OutboundOrder
{
    public long Id { get; set; } // 出库单 ID
    public string OrderNumber { get; set; } = string.Empty; // 出库单号
    public string OutboundType { get; set; } = string.Empty; // 出库类型
    public string Status { get; set; } = "Created"; // 出库单状态
    public long WarehouseId { get; set; } // 出库仓库 ID
    public long? BusinessPartnerId { get; set; } // 往来单位 ID
    public string? ExternalOrderNumber { get; set; } // 外部单号
    public DateTimeOffset CreatedAt { get; set; } // 创建时间
    public DateTimeOffset? CompletedAt { get; set; } // 完成时间
    public long CreatedByUserId { get; set; } // 创建人 ID

    public Warehouse Warehouse { get; set; } = null!; // 出库仓库
    public BusinessPartner? BusinessPartner { get; set; } // 往来单位
    public ICollection<OutboundOrderDetail> Details { get; set; } = []; // 出库明细
}

// 出库单明细
public class OutboundOrderDetail
{
    public long Id { get; set; } // 明细 ID
    public long OutboundOrderId { get; set; } // 所属出库单 ID
    public long MaterialId { get; set; } // 物料 ID
    public long? SourceLocationId { get; set; } // 来源库位 ID
    public decimal ExpectedQuantity { get; set; } // 预期出库数量
    public decimal ReservedQuantity { get; set; } // 已预留数量
    public decimal PickedQuantity { get; set; } // 已拣货数量
    public decimal ReviewedQuantity { get; set; } // 已复核数量

    public OutboundOrder OutboundOrder { get; set; } = null!; // 所属出库单
    public Material Material { get; set; } = null!; // 物料
}

// 拣货任务
public class PickingTask
{
    public long Id { get; set; } // 任务 ID
    public string TaskNumber { get; set; } = string.Empty; // 任务编号
    public long OutboundOrderId { get; set; } // 出库单 ID
    public long? AssignedUserId { get; set; } // 指派用户 ID

    public bool RouteOptimized { get; set; } // 路线是否已优化
    public int RouteSequence { get; set; } // 路线顺序
    public string Status { get; set; } = "Pending"; // 任务状态
    public DateTimeOffset? CompletedAt { get; set; } // 完成时间

    public OutboundOrder OutboundOrder { get; set; } = null!; // 对应出库单
    public ICollection<PickingTaskDetail> Details { get; set; } = []; // 拣货明细
}

// 拣货任务明细
public class PickingTaskDetail
{
    public long Id { get; set; } // 明细 ID
    public long PickingTaskId { get; set; } // 所属拣货任务 ID
    public long OutboundOrderDetailId { get; set; } // 出库单明细 ID
    public long LocationId { get; set; } // 拣货库位 ID

    public decimal RequiredQuantity { get; set; } // 需拣货数量
    public decimal PickedQuantity { get; set; } // 已拣货数量
    public int Sequence { get; set; } // 拣货顺序
}