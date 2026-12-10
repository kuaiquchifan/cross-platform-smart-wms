using Microsoft.EntityFrameworkCore;

namespace myserver.Data;

public class WmsDbContext(DbContextOptions<WmsDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<BusinessPartner> BusinessPartners => Set<BusinessPartner>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<InventoryTransaction> InventoryTransactions =>
        Set<InventoryTransaction>();

    public DbSet<InboundOrder> InboundOrders => Set<InboundOrder>();
    public DbSet<InboundOrderDetail> InboundOrderDetails =>
        Set<InboundOrderDetail>();
    public DbSet<InboundShelvingTask> InboundShelvingTasks =>
        Set<InboundShelvingTask>();

    public DbSet<OutboundOrder> OutboundOrders => Set<OutboundOrder>();
    public DbSet<OutboundOrderDetail> OutboundOrderDetails =>
        Set<OutboundOrderDetail>();
    public DbSet<PickingTask> PickingTasks => Set<PickingTask>();
    public DbSet<PickingTaskDetail> PickingTaskDetails =>
        Set<PickingTaskDetail>();

    public DbSet<StockCountingTask> CountingTasks => Set<StockCountingTask>();
    public DbSet<StockCountingTaskDetail> StockCountingTaskDetails =>
        Set<StockCountingTaskDetail>();
    public DbSet<TransferTask> TransferTasks => Set<TransferTask>();

    public DbSet<InventoryWarning> InventoryWarnings =>
        Set<InventoryWarning>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<UserMessage> UserMessages => Set<UserMessage>();
    public DbSet<OperationLog> OperationLogs => Set<OperationLog>();
    public DbSet<ScanRecord> ScanRecords => Set<ScanRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(x => x.UserName)
            .IsUnique();

        modelBuilder.Entity<Material>()
            .HasIndex(x => x.Code)
            .IsUnique();

        modelBuilder.Entity<Warehouse>()
            .HasIndex(x => x.Code)
            .IsUnique();

        modelBuilder.Entity<Location>()
            .HasOne(x => x.Parent)
            .WithMany(x => x.Children)
            .HasForeignKey(x => x.ParentLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UserRole>()
            .HasKey(x => new { x.UserId, x.RoleId });

        modelBuilder.Entity<UserMessage>()
            .HasIndex(x => new { x.MessageId, x.UserId })
            .IsUnique();

        modelBuilder.Entity<Inventory>()
            .Property(x => x.RowVersion)
            .HasColumnName("xmin")
            .IsRowVersion();
    }
}