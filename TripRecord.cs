using SQLite;

namespace MAD_Final_Assesment
{
    public class TripRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // 用户手动输入的 ID (如: V-2025-001)
        public string TripId { get; set; } = string.Empty;

        // 系统自动生成的唯一编号，代表“这一次”从开始到结束的录制
        public string SessionId { get; set; } = string.Empty;

        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime Timestamp { get; set; }
    }
}