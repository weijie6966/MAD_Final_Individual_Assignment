using SQLite;

namespace MAD_Final_Assesment
{
    public partial class DetailsPage : ContentPage
    {
        public DetailsPage(SQLiteAsyncConnection db, string sessionId)
        {
            InitializeComponent();
            lblSessionTitle.Text = $"Session ID: {sessionId}";
            LoadDetails(db, sessionId);
        }

        async void LoadDetails(SQLiteAsyncConnection db, string sessionId)
        {
            // 通过 SessionId 过滤出该场次的完整路径点
            var points = await db.Table<TripRecord>()
                                 .Where(v => v.SessionId == sessionId)
                                 .OrderBy(v => v.Timestamp)
                                 .ToListAsync();
            lstDetails.ItemsSource = points;
        }
    }
}