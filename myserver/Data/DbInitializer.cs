using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace myserver.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(WmsDbContext db)
    {
        // 避免向已有数据的数据库重复写入。
        if (await db.Users.AnyAsync()
            || await db.Roles.AnyAsync()
            || await db.UserRoles.AnyAsync()
            || await db.BusinessPartners.AnyAsync()
            || await db.Warehouses.AnyAsync()
            || await db.Locations.AnyAsync()
            || await db.Materials.AnyAsync()
            || await db.Inventories.AnyAsync()
            || await db.InventoryTransactions.AnyAsync()
            || await db.InventoryWarnings.AnyAsync()
            || await db.InboundOrders.AnyAsync()
            || await db.InboundOrderDetails.AnyAsync()
            || await db.InboundShelvingTasks.AnyAsync()
            || await db.OutboundOrders.AnyAsync()
            || await db.OutboundOrderDetails.AnyAsync()
            || await db.PickingTasks.AnyAsync()
            || await db.PickingTaskDetails.AnyAsync()
            || await db.CountingTasks.AnyAsync()
            || await db.StockCountingTaskDetails.AnyAsync()
            || await db.TransferTasks.AnyAsync()
            || await db.Messages.AnyAsync()
            || await db.UserMessages.AnyAsync()
            || await db.ScanRecords.AnyAsync()
            || await db.OperationLogs.AnyAsync())
        {
            throw new InvalidOperationException(
                "模拟数据初始化要求所有模型对应的表为空。");
        }

        await using var transaction = await db.Database.BeginTransactionAsync();

        var now = DateTimeOffset.UtcNow;

        var userNames = new[] { "zhangwei", "liuna", "wangfang", "chenlong", "zhoumin" };
        var displayNames = new[] { "张伟", "刘娜", "王芳", "陈龙", "周敏" };

        var roleCodes = new[] { "ADMIN", "WAREHOUSE_MANAGER", "RECEIVER", "PICKER", "AUDITOR" };
        var roleNames = new[] { "系统管理员", "仓库主管", "入库员", "拣货员", "盘点员" };

        var supplierNames = new[]
        {
            "华翔电子元件有限公司",
            "瑞丰包装材料有限公司",
            "恒达工业设备有限公司",
            "铭科塑料制品有限公司",
            "安泰精密机械有限公司"
        };

        var supplierContacts = new[] { "赵先生", "李女士", "王经理", "陈先生", "孙女士" };

        var customerNames = new[]
        {
            "中泽科技股份有限公司",
            "远通商贸有限公司",
            "嘉禾机电设备有限公司",
            "盛达零售连锁有限公司",
            "北辰智能制造有限公司"
        };

        var customerContacts = new[] { "林先生", "周女士", "张经理", "吴先生", "郑女士" };

        var warehouseNames = new[]
        {
            "华东中心仓",
            "华北区域仓",
            "华南配送仓",
            "西南备件仓",
            "华中转运仓"
        };

        var warehouseAddresses = new[]
        {
            "苏州市吴中区工业园路 28 号",
            "天津市西青区物流大道 16 号",
            "广州市番禺区南村镇仓储路 8 号",
            "成都市新都区工业东路 56 号",
            "武汉市东西湖区物流园二路 32 号"
        };

        var materialNames = new[]
        {
            "M4 不锈钢螺栓",
            "防静电包装袋",
            "小型直流电机",
            "工业轴承",
            "高强度瓦楞纸箱"
        };

        var materialCategories = new[] { "五金配件", "包装材料", "电子元件", "机械配件", "包装耗材" };
        var materialUnits = new[] { "箱", "卷", "台", "个", "件" };
        var materialSpecifications = new[] { "M4×20mm", "300×400mm", "DC 24V", "6204-2RS", "400×300×300mm" };

        var priorities = new[] { "High", "Normal", "Normal", "Low", "Normal" };
        for (var i = 1; i <= 5; i++)
        {
            var index = i - 1;
            var createdAt = now.AddDays(-10 + i);
            // 用户和角色
            var user = new User
            {
                UserName = userNames[index],
                DisplayName = displayNames[index],
                Email = $"{userNames[index]}@wms.example",
                IsEnabled = true,
                CreatedAt = createdAt,
                LastLoginAt = createdAt.AddHours(8)
            };

            user.PasswordHash = new PasswordHasher<User>()
                .HashPassword(user, "password123");

            var role = new Role
            {
                Code = roleCodes[index],
                Name = roleNames[index]
            };

            var userRole = new UserRole
            {
                User = user,
                Role = role
            };

            // 往来单位
            var supplier = new BusinessPartner
            {
                Code = $"SUP-{i:000}",
                Name = supplierNames[index],
                Type = PartnerType.Supplier,
                ContactName = supplierContacts[index],
                Phone = $"1380010{i:0000}",
                IsEnabled = true
            };

            var customer = new BusinessPartner
            {
                Code = $"CUS-{i:000}",
                Name = customerNames[index],
                Type = PartnerType.Customer,
                ContactName = customerContacts[index],
                Phone = $"1390010{i:0000}",
                IsEnabled = true
            };

            // 仓库、库位和物料
            var warehouse = new Warehouse
            {
                Code = $"WH-CN-{i:000}",
                Name = warehouseNames[index],
                Category = "标准成品仓",
                Address = warehouseAddresses[index],
                IsEnabled = true,
                CreatedAt = createdAt
            };

            var receivingLocation = new Location
            {
                Warehouse = warehouse,
                Code = $"A-01-RECV-{i:00}",
                Name = "收货暂存区",
                LocationType = "Receiving",
                Capacity = 800 + i * 100,
                IsEnabled = true
            };

            var storageLocation = new Location
            {
                Warehouse = warehouse,
                Code = $"B-{i:00}-01",
                Name = $"B 区 {i:00} 号货架",
                LocationType = "Storage",
                Capacity = 500 + i * 50,
                IsEnabled = true
            };

            var material = new Material
            {
                Code = $"MAT-{i:0000}",
                Name = materialNames[index],
                Category = materialCategories[index],
                Unit = materialUnits[index],
                Specification = materialSpecifications[index],
                Barcode = $"69012345{i:00000}",
                SafetyStock = 20 + index * 5,
                MaximumStock = 500 + index * 100,
                BatchManaged = true,
                SerialManaged = false,
                IsEnabled = true
            };

            db.UserRoles.Add(userRole);
            db.BusinessPartners.AddRange(supplier, customer);
            db.Locations.AddRange(receivingLocation, storageLocation);
            db.Materials.Add(material);
            await db.SaveChangesAsync();

            // 已完成入库 100 件，库存中预留 10 件用于待拣货出库单。
            var inbound = new InboundOrder
            {
                OrderNumber = $"IN-{i:000}",
                InboundType = "Purchase",
                Status = "Completed",
                Warehouse = warehouse,
                BusinessPartner = supplier,
                CreatedAt = now,
                CompletedAt = now,
                CreatedByUserId = user.Id
            };

            var inboundDetail = new InboundOrderDetail
            {
                InboundOrder = inbound,
                Material = material,
                TargetLocationId = storageLocation.Id,
                BatchNumber = $"BATCH-{i:000}",
                ExpectedQuantity = 100,
                ReceivedQuantity = 100,
                QualifiedQuantity = 100,
                ShelvedQuantity = 100
            };

            var outbound = new OutboundOrder
            {
                OrderNumber = $"OUT-{i:000}",
                OutboundType = "Sales",
                Status = "Created",
                Warehouse = warehouse,
                BusinessPartner = customer,
                CreatedAt = now,
                CreatedByUserId = user.Id
            };

            var outboundDetail = new OutboundOrderDetail
            {
                OutboundOrder = outbound,
                Material = material,
                SourceLocationId = storageLocation.Id,
                ExpectedQuantity = 10,
                ReservedQuantity = 10,
                PickedQuantity = 0,
                ReviewedQuantity = 0
            };

            db.InboundOrderDetails.Add(inboundDetail);
            db.OutboundOrderDetails.Add(outboundDetail);
            await db.SaveChangesAsync();

            var shelvingTask = new InboundShelvingTask
            {
                TaskNumber = $"SHELF-{i:000}",
                InboundOrderDetail = inboundDetail,
                FromLocationId = receivingLocation.Id,
                ToLocationId = storageLocation.Id,
                Quantity = 100,
                Status = "Completed",
                AssignedUserId = user.Id,
                CompletedAt = now
            };

            var inventory = new Inventory
            {
                Warehouse = warehouse,
                Location = storageLocation,
                Material = material,
                BatchNumber = $"BATCH-{i:000}",
                TotalQuantity = 100,
                AvailableQuantity = 90,
                ReservedQuantity = 10,
                ProductionDate = DateOnly.FromDateTime(now.UtcDateTime),
                ExpiryDate = DateOnly.FromDateTime(now.UtcDateTime.AddYears(1))
            };

            var inventoryTransaction = new InventoryTransaction
            {
                WarehouseId = warehouse.Id,
                LocationId = storageLocation.Id,
                MaterialId = material.Id,
                Direction = "In",
                TransactionType = "Inbound",
                Quantity = 100,
                BeforeQuantity = 0,
                AfterQuantity = 100,
                SourceType = "InboundOrder",
                SourceId = inbound.Id,
                OperatorId = user.Id,
                OccurredAt = now
            };

            var pickingTask = new PickingTask
            {
                TaskNumber = $"PICK-{i:000}",
                OutboundOrder = outbound,
                AssignedUserId = user.Id,
                RouteOptimized = false,
                RouteSequence = 1,
                Status = "Pending",
                Details =
                [
                    new PickingTaskDetail
                    {
                        OutboundOrderDetailId = outboundDetail.Id,
                        LocationId = storageLocation.Id,
                        RequiredQuantity = 10,
                        PickedQuantity = 0,
                        Sequence = 1
                    }
                ]
            };

            var countingTask = new StockCountingTask
            {
                TaskNumber = $"COUNT-{i:000}",
                WarehouseId = warehouse.Id,
                Status = "Pending",
                AssignedUserId = user.Id,
                CreatedAt = now,
                Details =
                [
                    new StockCountingTaskDetail
                    {
                        LocationId = storageLocation.Id,
                        MaterialId = material.Id,
                        BookQuantity = 100,
                        ActualQuantity = 0,
                        DifferenceQuantity = 0
                    }
                ]
            };

            var transferTask = new TransferTask
            {
                TaskNumber = $"TRANSFER-{i:000}",
                MaterialId = material.Id,
                FromLocationId = storageLocation.Id,
                ToLocationId = receivingLocation.Id,
                Quantity = 5,
                Status = "Pending",
                AssignedUserId = user.Id,
                CreatedAt = now
            };

            var warning = new InventoryWarning
            {
                WarehouseId = warehouse.Id,
                LocationId = storageLocation.Id,
                MaterialId = material.Id,
                WarningType = "LowStock",
                Status = "Pending",
                Content = $"{material.Name} 库存已接近安全库存，请及时补货。",
                Priority = priorities[index],
                CreatedAt = createdAt.AddHours(6)
            };

            var message = new Message
            {
                Category = "Task",
                Title = $"入库上架任务已生成：{shelvingTask.TaskNumber}",
                Content = $"物料 {material.Name} 已完成收货，请前往 {storageLocation.Name} 进行上架核对。",
                Priority = "Normal",
                SenderUserId = user.Id,
                CreatedAt = createdAt.AddMinutes(30),
                IsPublished = true
            };

            var scanRecord = new ScanRecord
            {
                ScanType = "Inbound",
                Barcode = material.Barcode!,
                SourceType = "InboundOrder",
                SourceId = inbound.Id,
                MaterialId = material.Id,
                Quantity = 100,
                OperatorId = user.Id,
                ScannedAt = now
            };

            var operationLog = new OperationLog
            {
                UserId = user.Id,
                OperatorName = user.DisplayName!,
                OperationType = "CreateInboundOrder",
                Description = $"创建采购入库单 {inbound.OrderNumber}",
                EntityType = "InboundOrder",
                EntityId = inbound.Id,
                OperationTime = createdAt
            };

            db.InboundShelvingTasks.Add(shelvingTask);
            db.Inventories.Add(inventory);
            db.InventoryTransactions.Add(inventoryTransaction);
            db.PickingTasks.Add(pickingTask);
            db.CountingTasks.Add(countingTask);
            db.TransferTasks.Add(transferTask);
            db.InventoryWarnings.Add(warning);
            db.Messages.Add(message);
            db.ScanRecords.Add(scanRecord);
            db.OperationLogs.Add(operationLog);

            await db.SaveChangesAsync();
        }
        await transaction.CommitAsync();
    }
}