using SQLite; //
using System.Collections.ObjectModel;
using System.Linq;

namespace MAD_Final_Assesment
{
    // 定义用于列表显示的汇总类
    public class TripSummary
    {
        public string TripId { get; set; } = string.Empty;
        public string SessionId { get; set; } = string.Empty;

        // UI 显示用的格式化属性
        public string DisplayTitle => $"ID: {TripId}";
        public string DisplaySession => $"Session: {SessionId}";

        public int DataPointsCount { get; set; }
        public string TimeRange { get; set; } = string.Empty;
    }

    public partial class HistoryPage : ContentPage
    {
        // SQLite 异步连接对象
        SQLiteAsyncConnection _database;
        List<TripSummary> _allGroupedData = new();

        public HistoryPage(SQLiteAsyncConnection database)
        {
            InitializeComponent();
            _database = database;
        }

        // 每次进入页面时刷新数据
        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadGroupedData();
        }

        async void LoadGroupedData()
        {
            try
            {
                // 第一步：从 SQLite 获取所有原始坐标点
                var allData = await _database.Table<TripRecord>().ToListAsync();

                if (allData == null || !allData.Any()) return;

                // 第二步：使用 LINQ 按照 TripId 和 SessionId 进行分组（实现层级记录）
                _allGroupedData = allData
                    .GroupBy(x => new { x.TripId, x.SessionId })
                    .Select(g => new TripSummary
                    {
                        TripId = g.Key.TripId,
                        SessionId = g.Key.SessionId,
                        DataPointsCount = g.Count(), // 统计该场次的点数
                        TimeRange = $"{g.Min(x => x.Timestamp):HH:mm} - {g.Max(x => x.Timestamp):HH:mm}"
                    })
                    .OrderByDescending(x => x.TripId)
                    .ToList();

                // 绑定数据到 CollectionView
                collRecords.ItemsSource = _allGroupedData;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading history: {ex.Message}");
            }
        }

        // 搜索过滤逻辑
        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            var searchTerm = e.NewTextValue?.ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                collRecords.ItemsSource = _allGroupedData;
            }
            else
            {
                collRecords.ItemsSource = _allGroupedData
                    .Where(x => x.TripId.ToLower().Contains(searchTerm))
                    .ToList();
            }
        }

        // 处理点击跳转逻辑 (解决点击灵敏度核心点)
        private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // 获取当前点击选中的行程汇总对象
            if (e.CurrentSelection.FirstOrDefault() is TripSummary selected)
            {
                // 跳转到详细页面，并把对应的 SessionId 传过去
                await Navigation.PushAsync(new DetailsPage(_database, selected.SessionId));

                // 【关键修复】点击跳转后立刻清空选中项
                // 这样整个卡片区域会恢复到“可点击”状态，解决点击奇怪位置才有反应的问题
                if (sender is CollectionView collectionView)
                {
                    collectionView.SelectedItem = null;
                }
            }
        }
    }
}