[![English](https://img.shields.io/badge/README-English-2ea44f?style=for-the-badge)](README.md)
[![中文](https://img.shields.io/badge/README-中文-ffb703?style=for-the-badge)](README_zh.md)

# Cross-Platform Smart WMS

基于 **.NET 9、.NET MAUI、ASP.NET Core、Entity Framework Core 和 PostgreSQL** 构建的跨平台智能仓储管理系统。项目采用前后端分离架构，结合 MAUI 桌面客户端、RESTful Web API、JWT 身份认证及关系型数据库，为仓库业务提供用户管理、库存查询、入库出库、基础资料维护、统计报表和消息通知等统一化解决方案。

项目采用前后端分离：

- `myclient`：.NET MAUI Windows 客户端
- `myserver`：ASP.NET Core Web API
- PostgreSQL：业务数据存储
- JWT：用户认证与接口授权

## 功能概览

### 客户端

- 用户注册、登录和退出
- 个人资料查询与修改
- 用户密码修改
- WMS 控制台
- 实时库存概览
- 入库作业看板
- 出库作业看板
- 仓库、库位、物料及往来单位基础资料
- 报表统计与操作日志查询
- 消息中心、消息筛选和已读状态
- JWT Token 本地持久化

### 后端

- PostgreSQL 数据持久化
- Entity Framework Core 迁移
- JWT Bearer 身份认证
- ASP.NET Core Identity 密码哈希
- 用户角色模型
- 仓库、库位、物料、库存和库存事务模型
- 入库、上架、出库和拣货模型
- 盘点、移库、库存预警、消息、扫码记录及操作日志模型
- 模拟业务数据初始化

## 技术栈

| 模块           | 技术                                           |
| -------------- | ---------------------------------------------- |
| 客户端         | .NET MAUI 9                                    |
| UI 架构        | MVVM                                           |
| 导航与依赖注入 | Prism.DryIoc.Maui                              |
| UI 组件        | CommunityToolkit.Maui、Syncfusion.Maui.Toolkit |
| 后端           | ASP.NET Core 9                                 |
| ORM            | Entity Framework Core 9                        |
| 数据库         | PostgreSQL                                     |
| 认证           | JWT Bearer                                     |
| 密码保护       | ASP.NET Core PasswordHasher                    |
| API 文档格式   | OpenAPI                                        |

## 项目结构

```text
cross-platform-smart-wms
├── myclient                          # MAUI 客户端
│   ├── Dtos                          # 客户端请求与响应模型
│   ├── Models                        # 菜单等客户端模型
│   ├── Platforms                     # Windows、Android、iOS 等平台代码
│   ├── Resources                     # 图片、字体、样式与资源
│   ├── Services                      # API、认证、存储及仓储服务
│   ├── ViewModels                    # MVVM 视图模型
│   ├── Views                         # 登录、控制台及业务页面
│   ├── MauiProgram.cs                # 依赖注入与应用启动配置
│   └── myclient.csproj
├── myserver                          # ASP.NET Core 服务端
│   ├── Authentication                # JWT 配置及 Token 服务
│   ├── Controllers                   # Web API 控制器
│   ├── Data                          # DbContext 与模拟数据初始化
│   ├── Dtos                          # API 请求与响应模型
│   ├── Migrations                    # EF Core 迁移
│   ├── Models                        # WMS 领域模型
│   ├── appsettings.json
│   ├── Program.cs                    # 服务注册和启动入口
│   └── myserver.csproj
└── cross-platform-smart-wms.sln
```

## 环境要求

.NET 9 SDK
PostgreSQL
Visual Studio 2022 或 Visual Studio 2026
.NET MAUI 工作负载
Windows 10 1809 或更高版本
Visual Studio Code

### 安装 MAUI 工作负载

```shell
dotnet workload install maui-windows
```

### 数据库迁移

进入服务端目录并恢复本地 EF Core 工具：

```shell
cd myserver
dotnet tool restore
dotnet ef database update
dotnet ef migrations add MigrationName
dotnet ef database update
```

### 初始化模拟数据

项目提供了 --seed-demo 参数，用于创建完整的 WMS 演示数据。

```shell
cd myserver
dotnet run --launch-profile http -- --seed-demo
```

## 启动项目

### 启动后端

```shell
cd myserver
dotnet restore
dotnet run --launch-profile http
```

### 启动 Windows 客户端(前端)

在另一个终端中执行：

```shell
cd myclient
dotnet restore
dotnet run -f net9.0-windows10.0.19041.0
```

## 许可协议

本项目为开源项目，遵循 **Apache 2.0** 许可协议。

## 作者与致谢

Author: Junliang Li   
Email: 940747544@qq.com
