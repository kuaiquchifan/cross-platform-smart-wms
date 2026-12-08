using System.Collections.ObjectModel;
using Prism.Commands;
using Prism.Mvvm;

namespace myclient.ViewModels;

public class MessageCenterViewModel : BindableBase
{
    private readonly List<MessageCenterItem> _allMessages = [];
    private string _searchText = string.Empty;
    private string _selectedCategory = "全部";

    public ObservableCollection<MessageCenterItem> FilteredMessages { get; } = [];

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                RefreshMessages();
            }
        }
    }

    public string SelectedCategory
    {
        get => _selectedCategory;
        private set
        {
            if (SetProperty(ref _selectedCategory, value))
            {
                RefreshMessages();
            }
        }
    }

    public int TotalCount => _allMessages.Count;
    public int UnreadCount => _allMessages.Count(x => !x.IsRead);
    public int ReadCount => _allMessages.Count(x => x.IsRead);
    public int InventoryWarningCount =>
        _allMessages.Count(x => x.Category == "库存预警");

    public int TaskReminderCount =>
        _allMessages.Count(x => x.Category == "任务提醒");

    public int AnnouncementCount =>
        _allMessages.Count(x => x.Category == "系统公告");

    public double ReadProgress =>
        TotalCount == 0 ? 0 : (double)ReadCount / TotalCount;

    public double InventoryWarningProgress =>
        TotalCount == 0 ? 0 : (double)InventoryWarningCount / TotalCount;

    public double TaskReminderProgress =>
        TotalCount == 0 ? 0 : (double)TaskReminderCount / TotalCount;

    public double AnnouncementProgress =>
        TotalCount == 0 ? 0 : (double)AnnouncementCount / TotalCount;

    public DelegateCommand<MessageCenterItem> MarkAsReadCommand { get; }
    public DelegateCommand MarkAllAsReadCommand { get; }
    public DelegateCommand<string> SelectCategoryCommand { get; }

    public MessageCenterViewModel()
    {
        MarkAsReadCommand =
            new DelegateCommand<MessageCenterItem>(MarkAsRead);

        MarkAllAsReadCommand =
            new DelegateCommand(
                MarkAllAsRead,
                () => UnreadCount > 0);

        SelectCategoryCommand =
            new DelegateCommand<string>(category =>
            {
                if (!string.IsNullOrWhiteSpace(category))
                {
                    SelectedCategory = category;
                }
            });

        LoadDemoData();
    }

    private void LoadDemoData()
    {
        _allMessages.AddRange(
        [
            new(
                "库存预警",
                "包装材料库存低于安全库存",
                "当前库存 18 件，安全库存为 50 件，请及时补货。",
                "系统",
                new DateTime(2026, 12, 3, 16, 30, 0),
                "紧急",
                false,
                MarkAsRead),

            new(
                "任务提醒",
                "原材料盘点任务即将到期",
                "盘点单 PD20261203008 将于今日 18:00 到期。",
                "张主管",
                new DateTime(2026, 12, 3, 15, 20, 0),
                "较高",
                false,
                MarkAsRead),

            new(
                "系统公告",
                "仓储系统维护通知",
                "系统计划于 2026-12-05 22:00 至 23:00 进行维护。",
                "管理员",
                new DateTime(2026, 12, 3, 14, 0, 0),
                "普通",
                true,
                MarkAsRead),

            new(
                "库存预警",
                "电子元件批次即将到期",
                "批次 DZ20260812 还有 15 天到期，请优先安排出库。",
                "系统",
                new DateTime(2026, 12, 3, 11, 45, 0),
                "较高",
                false,
                MarkAsRead),

            new(
                "任务提醒",
                "出库任务已完成",
                "出库单 CK20261203021 已完成复核并成功出库。",
                "李仓管",
                new DateTime(2026, 12, 3, 10, 18, 0),
                "普通",
                true,
                MarkAsRead),

            new(
                "系统公告",
                "仓库盘点制度更新",
                "新版仓库盘点操作规范已发布，请及时查看。",
                "管理员",
                new DateTime(2026, 12, 2, 17, 30, 0),
                "普通",
                true,
                MarkAsRead)
        ]);

        RefreshMessages();
        RaiseStatisticProperties();
    }

    private void MarkAsRead(MessageCenterItem? message)
    {
        if (message is null || message.IsRead)
        {
            return;
        }

        message.MarkAsRead();
        RefreshMessages();
        RaiseStatisticProperties();
        MarkAllAsReadCommand.RaiseCanExecuteChanged();
    }

    private void MarkAllAsRead()
    {
        foreach (var message in _allMessages)
        {
            message.MarkAsRead();
        }

        RefreshMessages();
        RaiseStatisticProperties();
        MarkAllAsReadCommand.RaiseCanExecuteChanged();
    }

    private void RefreshMessages()
    {
        var keyword = SearchText.Trim();

        var messages = _allMessages
            .Where(message =>
                SelectedCategory == "全部" ||
                message.Category == SelectedCategory)
            .Where(message =>
                string.IsNullOrWhiteSpace(keyword) ||
                message.Title.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase) ||
                message.Content.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase) ||
                message.Category.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase))
            .OrderBy(message => message.IsRead)
            .ThenByDescending(message => message.CreatedAt);

        FilteredMessages.Clear();

        foreach (var message in messages)
        {
            FilteredMessages.Add(message);
        }
    }

    private void RaiseStatisticProperties()
    {
        RaisePropertyChanged(nameof(TotalCount));
        RaisePropertyChanged(nameof(UnreadCount));
        RaisePropertyChanged(nameof(ReadCount));
        RaisePropertyChanged(nameof(InventoryWarningCount));
        RaisePropertyChanged(nameof(TaskReminderCount));
        RaisePropertyChanged(nameof(AnnouncementCount));
        RaisePropertyChanged(nameof(ReadProgress));
        RaisePropertyChanged(nameof(InventoryWarningProgress));
        RaisePropertyChanged(nameof(TaskReminderProgress));
        RaisePropertyChanged(nameof(AnnouncementProgress));
    }
}

public class MessageCenterItem : BindableBase
{
    private bool _isRead;

    public MessageCenterItem(
        string category,
        string title,
        string content,
        string sender,
        DateTime createdAt,
        string priority,
        bool isRead,
        Action<MessageCenterItem> markAsRead)
    {
        Category = category;
        Title = title;
        Content = content;
        Sender = sender;
        CreatedAt = createdAt;
        Priority = priority;
        _isRead = isRead;

        MarkAsReadCommand = new DelegateCommand(
            () => markAsRead(this),
            () => IsUnread);
    }

    public DelegateCommand MarkAsReadCommand { get; }

    public string Category { get; }
    public string Title { get; }
    public string Content { get; }
    public string Sender { get; }
    public DateTime CreatedAt { get; }
    public string Priority { get; }

    public bool IsRead
    {
        get => _isRead;
        private set
        {
            if (SetProperty(ref _isRead, value))
            {
                RaisePropertyChanged(nameof(IsUnread));
                RaisePropertyChanged(nameof(ReadStatusText));
                MarkAsReadCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool IsUnread => !IsRead;

    public string ReadStatusText => IsRead ? "已读" : "未读";

    public string CategoryColor => Category switch
    {
        "库存预警" => "#EF6C00",
        "任务提醒" => "#6D5BD0",
        "系统公告" => "#2E7D32",
        _ => "#1976D2"
    };

    public string PriorityColor => Priority switch
    {
        "紧急" => "#D13438",
        "较高" => "#EF6C00",
        _ => "#1976D2"
    };

    public void MarkAsRead()
    {
        IsRead = true;
    }
}
