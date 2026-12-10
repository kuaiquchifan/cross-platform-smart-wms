public enum PartnerType
{
    Supplier,
    Customer,
    Both
}

public class BusinessPartner
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public PartnerType Type { get; set; }
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public bool IsEnabled { get; set; }

    public ICollection<InboundOrder> InboundOrders { get; set; } = [];
    public ICollection<OutboundOrder> OutboundOrders { get; set; } = [];
}