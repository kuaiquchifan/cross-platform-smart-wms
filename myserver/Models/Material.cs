// 物料信息
public class Material
{
    public long Id { get; set; } // 物料 ID
    public string Code { get; set; } = string.Empty; // 物料编码
    public string Name { get; set; } = string.Empty; // 物料名称
    public string? Category { get; set; } // 物料类别
    public string Unit { get; set; } = "件"; // 计量单位
    public string? Specification { get; set; } // 规格
    public string? Barcode { get; set; } // 条码
    public decimal SafetyStock { get; set; } // 安全库存
    public decimal MaximumStock { get; set; } // 最大库存
    public bool BatchManaged { get; set; } // 是否按批次管理
    public bool SerialManaged { get; set; } // 是否按序列号管理
    public bool IsEnabled { get; set; } = true; // 是否启用
}