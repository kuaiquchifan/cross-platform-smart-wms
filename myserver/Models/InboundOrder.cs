// 入库单
public class InboundOrder
{
    public long Id { get; set; } // 入库单 ID
    public string OrderNumber { get; set; } = string.Empty; // 入库单号
    public string InboundType { get; set; } = string.Empty; // 入库类型
    public string Status { get; set; } = "Created"; // 入库单状态
    public long WarehouseId { get; set; } // 入库仓库 ID
    public long? BusinessPartnerId { get; set; } // 往来单位 ID
    public string? ExternalOrderNumber { get; set; } // 外部单号
    public DateTimeOffset CreatedAt { get; set; } // 创建时间
    public DateTimeOffset? CompletedAt { get; set; } // 完成时间
    public long CreatedByUserId { get; set; } // 创建人 ID

    public Warehouse Warehouse { get; set; } = null!; // 入库仓库
    public BusinessPartner? BusinessPartner { get; set; } // 往来单位
    public ICollection<InboundOrderDetail> Details { get; set; } = []; // 入库明细
}

// 入库单明细
public class InboundOrderDetail
{
    public long Id { get; set; } // 明细 ID
    public long InboundOrderId { get; set; } // 所属入库单 ID
    public long MaterialId { get; set; } // 物料 ID
    public long? TargetLocationId { get; set; } // 目标库位 ID
    public string? BatchNumber { get; set; } // 批次号
    public string? SerialNumber { get; set; } // 序列号
    public decimal ExpectedQuantity { get; set; } // 预期入库数量
    public decimal ReceivedQuantity { get; set; } // 已收货数量
    public decimal QualifiedQuantity { get; set; } // 检验合格数量
    public decimal ShelvedQuantity { get; set; } // 已上架数量

    public InboundOrder InboundOrder { get; set; } = null!; // 所属入库单
    public Material Material { get; set; } = null!; // 物料
}

// 入库上架任务
public class InboundShelvingTask
{
    public long Id { get; set; } // 任务 ID
    public string TaskNumber { get; set; } = string.Empty; // 任务编号
    public long InboundOrderDetailId { get; set; } // 入库明细 ID
    public long FromLocationId { get; set; } // 来源库位 ID
    public long ToLocationId { get; set; } // 目标库位 ID

    public decimal Quantity { get; set; } // 上架数量
    public string Status { get; set; } = "Pending"; // 任务状态
    public long? AssignedUserId { get; set; } // 指派用户 ID
    public DateTimeOffset? CompletedAt { get; set; } // 完成时间

    public InboundOrderDetail InboundOrderDetail { get; set; } = null!; // 对应入库明细
}