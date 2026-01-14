using FluentMigrator;

namespace HrManagement.Api.Data.Migrations;

/// <summary>
/// Cleans up old test data and creates proper sample data for Activity module
/// that matches the user profiles from Spring server.
/// 
/// This migration is SKIPPED in Testing environment to preserve test data.
/// Applied in: Development, Production (Docker, GCP)
/// 
/// Creates:
/// - 2 IN_PROGRESS activities
/// - 5 COMPLETED activities
/// - 5 CLOSED activities
/// With corresponding participants and activity logs
/// 
/// User ID Mapping (from Spring Profile):
/// - u2b3c4d5-f6a7-8901-bcde-f12345678901 = Tran Thi Binh (MANAGER) - reviewer
/// - u1a2b3c4-e5f6-7890-abcd-ef1234567890 = Nguyen Van An (EMPLOYEE)
/// - u5e6f7a8-c9d0-1234-ef01-345678901234 = Hoang Van Em (EMPLOYEE) - main demo
/// - u8b9c0d1-f2a3-4567-1234-678901234567 = Nguyen Thi Hoa (EMPLOYEE)
/// - u6f7a8b9-d0e1-2345-f012-456789012345 = Vo Thi Phuong (EMPLOYEE)
/// - u0d1e2f3-b4c5-6789-3456-890123456789 = Le Thi Lan (EMPLOYEE)
/// </summary>
[Migration(20260114190200)]
public class M202601_020_CleanupAndFixActivitySampleData : Migration
{
    // Activity banner URL
    private const string ActivityBannerUrl = "https://storage.googleapis.com/hr-management-bucket/activity-banner.jpg";
    private const string ActivityLogProofSampleUrl = "https://storage.googleapis.com/hr-management-bucket/activity-log-sample.jpg";

    // User IDs from Spring Profile
    private const string ManagerBinhId = "u2b3c4d5-f6a7-8901-bcde-f12345678901";
    private const string EmployeeEmId = "u5e6f7a8-c9d0-1234-ef01-345678901234";
    private const string EmployeeAnId = "u1a2b3c4-e5f6-7890-abcd-ef1234567890";
    private const string EmployeeHoaId = "u8b9c0d1-f2a3-4567-1234-678901234567";
    private const string EmployeePhuongId = "u6f7a8b9-d0e1-2345-f012-456789012345";
    private const string EmployeeLanId = "u0d1e2f3-b4c5-6789-3456-890123456789";

    public override void Up()
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

        // Skip in Testing environment to preserve integration test data
        if (string.Equals(environment, "Testing", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        // =====================================================================
        // STEP 1: CLEANUP OLD SAMPLE DATA
        // =====================================================================

        // Delete old activity logs
        Execute.Sql(@"
            DELETE FROM activity_log 
            WHERE activity_log_id LIKE 'log-%'
               OR activity_log_id LIKE 'log-prod-%';
        ");

        // Delete old participants
        Execute.Sql(@"
            DELETE FROM participant 
            WHERE participant_id LIKE 'participant-%'
               OR participant_id LIKE 'participant-prod-%'
               OR employee_id LIKE 'employee-%';
        ");

        // Delete old activities
        Execute.Sql(@"
            DELETE FROM activity 
            WHERE activity_id LIKE 'activity-%';
        ");

        // =====================================================================
        // STEP 2: CREATE IN_PROGRESS ACTIVITIES (2)
        // =====================================================================

        // Activity 1: Current running challenge
        Insert.IntoTable("activity").Row(new
        {
            activity_id = "act-ip-001",
            name = "Thử thách Chạy bộ Tháng 1/2026",
            activity_type = "RUNNING",
            template_id = "RUNNING_SIMPLE",
            description = "Cùng nhau chạy bộ đầu năm mới! Mục tiêu: 50km trong tháng 1.",
            banner_url = ActivityBannerUrl,
            start_date = new DateTime(2026, 1, 1),
            end_date = new DateTime(2026, 1, 31),
            status = "IN_PROGRESS",
            config = @"{
                ""min_pace"": 4.0,
                ""max_pace"": 15.0,
                ""min_distance_per_log"": 1.0,
                ""max_distance_per_day"": 42.0,
                ""points_per_km"": 10,
                ""bonus_weekend_multiplier"": 1.5
            }",
            created_at = new DateTime(2026, 1, 1)
        });

        // Activity 2: Winter fitness program
        Insert.IntoTable("activity").Row(new
        {
            activity_id = "act-ip-002",
            name = "Chương trình Rèn luyện Sức khỏe Mùa Đông",
            activity_type = "RUNNING",
            template_id = "RUNNING_SIMPLE",
            description = "Duy trì sức khỏe trong mùa đông với các bài tập chạy bộ.",
            banner_url = ActivityBannerUrl,
            start_date = new DateTime(2026, 1, 15),
            end_date = new DateTime(2026, 2, 15),
            status = "IN_PROGRESS",
            config = @"{
                ""min_pace"": 4.0,
                ""max_pace"": 15.0,
                ""min_distance_per_log"": 0.5,
                ""max_distance_per_day"": 30.0,
                ""points_per_km"": 12,
                ""bonus_weekend_multiplier"": 2.0
            }",
            created_at = new DateTime(2026, 1, 1)
        });

        // =====================================================================
        // STEP 3: CREATE COMPLETED ACTIVITIES (5)
        // =====================================================================

        Insert.IntoTable("activity").Row(new
        {
            activity_id = "act-comp-001",
            name = "Thử thách Chạy bộ Tháng 12/2025",
            activity_type = "RUNNING",
            template_id = "RUNNING_SIMPLE",
            description = "Thử thách chạy bộ tháng cuối năm 2025.",
            banner_url = ActivityBannerUrl,
            start_date = new DateTime(2025, 12, 1),
            end_date = new DateTime(2025, 12, 31),
            status = "COMPLETED",
            config = @"{""min_pace"": 4.0, ""max_pace"": 15.0, ""min_distance_per_log"": 1.0, ""max_distance_per_day"": 42.0, ""points_per_km"": 10, ""bonus_weekend_multiplier"": 1.5}",
            created_at = new DateTime(2025, 11, 25)
        });

        Insert.IntoTable("activity").Row(new
        {
            activity_id = "act-comp-002",
            name = "Giải Chạy Cuối Tuần Tháng 11",
            activity_type = "RUNNING",
            template_id = "RUNNING_SIMPLE",
            description = "Sự kiện chạy bộ cuối tuần dành cho nhân viên.",
            banner_url = ActivityBannerUrl,
            start_date = new DateTime(2025, 11, 1),
            end_date = new DateTime(2025, 11, 30),
            status = "COMPLETED",
            config = @"{""min_pace"": 4.0, ""max_pace"": 15.0, ""min_distance_per_log"": 1.0, ""max_distance_per_day"": 42.0, ""points_per_km"": 10, ""bonus_weekend_multiplier"": 1.5}",
            created_at = new DateTime(2025, 10, 25)
        });

        Insert.IntoTable("activity").Row(new
        {
            activity_id = "act-comp-003",
            name = "Marathon Training Q4/2025",
            activity_type = "RUNNING",
            template_id = "RUNNING_SIMPLE",
            description = "Chương trình huấn luyện marathon quý 4.",
            banner_url = ActivityBannerUrl,
            start_date = new DateTime(2025, 10, 1),
            end_date = new DateTime(2025, 10, 31),
            status = "COMPLETED",
            config = @"{""min_pace"": 4.0, ""max_pace"": 12.0, ""min_distance_per_log"": 3.0, ""max_distance_per_day"": 42.0, ""points_per_km"": 15, ""bonus_weekend_multiplier"": 1.5}",
            created_at = new DateTime(2025, 9, 25)
        });

        Insert.IntoTable("activity").Row(new
        {
            activity_id = "act-comp-004",
            name = "Thử thách Chạy bộ Mùa Thu",
            activity_type = "RUNNING",
            template_id = "RUNNING_SIMPLE",
            description = "Chạy bộ trong tiết trời mát mẻ mùa thu.",
            banner_url = ActivityBannerUrl,
            start_date = new DateTime(2025, 9, 1),
            end_date = new DateTime(2025, 9, 30),
            status = "COMPLETED",
            config = @"{""min_pace"": 4.0, ""max_pace"": 15.0, ""min_distance_per_log"": 1.0, ""max_distance_per_day"": 42.0, ""points_per_km"": 10, ""bonus_weekend_multiplier"": 1.5}",
            created_at = new DateTime(2025, 8, 25)
        });

        Insert.IntoTable("activity").Row(new
        {
            activity_id = "act-comp-005",
            name = "Summer Fitness Challenge 2025",
            activity_type = "RUNNING",
            template_id = "RUNNING_SIMPLE",
            description = "Thử thách sức khỏe mùa hè 2025.",
            banner_url = ActivityBannerUrl,
            start_date = new DateTime(2025, 6, 1),
            end_date = new DateTime(2025, 8, 31),
            status = "COMPLETED",
            config = @"{""min_pace"": 4.0, ""max_pace"": 15.0, ""min_distance_per_log"": 1.0, ""max_distance_per_day"": 42.0, ""points_per_km"": 10, ""bonus_weekend_multiplier"": 1.5}",
            created_at = new DateTime(2025, 5, 25)
        });

        // =====================================================================
        // STEP 4: CREATE CLOSED ACTIVITIES (5)
        // =====================================================================

        Insert.IntoTable("activity").Row(new
        {
            activity_id = "act-closed-001",
            name = "Giải Chạy Tết Dương Lịch 2025",
            activity_type = "RUNNING",
            template_id = "RUNNING_SIMPLE",
            description = "Sự kiện đã đóng đăng ký.",
            banner_url = ActivityBannerUrl,
            start_date = new DateTime(2025, 1, 1),
            end_date = new DateTime(2025, 1, 15),
            status = "CLOSED",
            config = @"{""min_pace"": 4.0, ""max_pace"": 15.0, ""min_distance_per_log"": 1.0, ""max_distance_per_day"": 42.0, ""points_per_km"": 10, ""bonus_weekend_multiplier"": 1.5}",
            created_at = new DateTime(2024, 12, 20)
        });

        Insert.IntoTable("activity").Row(new
        {
            activity_id = "act-closed-002",
            name = "Thử thách Valentine 2025",
            activity_type = "RUNNING",
            template_id = "RUNNING_SIMPLE",
            description = "Chạy bộ đôi, lan tỏa yêu thương.",
            banner_url = ActivityBannerUrl,
            start_date = new DateTime(2025, 2, 1),
            end_date = new DateTime(2025, 2, 28),
            status = "CLOSED",
            config = @"{""min_pace"": 4.0, ""max_pace"": 15.0, ""min_distance_per_log"": 1.0, ""max_distance_per_day"": 42.0, ""points_per_km"": 10, ""bonus_weekend_multiplier"": 1.5}",
            created_at = new DateTime(2025, 1, 20)
        });

        Insert.IntoTable("activity").Row(new
        {
            activity_id = "act-closed-003",
            name = "Spring Running Festival",
            activity_type = "RUNNING",
            template_id = "RUNNING_SIMPLE",
            description = "Lễ hội chạy bộ mùa xuân.",
            banner_url = ActivityBannerUrl,
            start_date = new DateTime(2025, 3, 1),
            end_date = new DateTime(2025, 3, 31),
            status = "CLOSED",
            config = @"{""min_pace"": 4.0, ""max_pace"": 15.0, ""min_distance_per_log"": 1.0, ""max_distance_per_day"": 42.0, ""points_per_km"": 10, ""bonus_weekend_multiplier"": 1.5}",
            created_at = new DateTime(2025, 2, 20)
        });

        Insert.IntoTable("activity").Row(new
        {
            activity_id = "act-closed-004",
            name = "Giải Chạy 30/4 - 1/5",
            activity_type = "RUNNING",
            template_id = "RUNNING_SIMPLE",
            description = "Sự kiện chạy bộ kỷ niệm ngày lễ lớn.",
            banner_url = ActivityBannerUrl,
            start_date = new DateTime(2025, 4, 25),
            end_date = new DateTime(2025, 5, 5),
            status = "CLOSED",
            config = @"{""min_pace"": 4.0, ""max_pace"": 15.0, ""min_distance_per_log"": 1.0, ""max_distance_per_day"": 42.0, ""points_per_km"": 10, ""bonus_weekend_multiplier"": 1.5}",
            created_at = new DateTime(2025, 4, 10)
        });

        Insert.IntoTable("activity").Row(new
        {
            activity_id = "act-closed-005",
            name = "Thử thách Chạy bộ Tháng 5",
            activity_type = "RUNNING",
            template_id = "RUNNING_SIMPLE",
            description = "Thử thách đã kết thúc đăng ký.",
            banner_url = ActivityBannerUrl,
            start_date = new DateTime(2025, 5, 1),
            end_date = new DateTime(2025, 5, 31),
            status = "CLOSED",
            config = @"{""min_pace"": 4.0, ""max_pace"": 15.0, ""min_distance_per_log"": 1.0, ""max_distance_per_day"": 42.0, ""points_per_km"": 10, ""bonus_weekend_multiplier"": 1.5}",
            created_at = new DateTime(2025, 4, 25)
        });

        // =====================================================================
        // STEP 5: CREATE PARTICIPANTS FOR IN_PROGRESS ACTIVITIES
        // =====================================================================

        // Participants for act-ip-001 (Current challenge)
        Insert.IntoTable("participant").Row(new
        {
            participant_id = "part-ip1-em",
            activity_id = "act-ip-001",
            employee_id = EmployeeEmId,
            employee_name = "Hoang Van Em",
            joined_at = new DateTime(2026, 1, 1),
            status = "ACTIVE",
            total_score = 85
        });

        Insert.IntoTable("participant").Row(new
        {
            participant_id = "part-ip1-an",
            activity_id = "act-ip-001",
            employee_id = EmployeeAnId,
            employee_name = "Nguyen Van An",
            joined_at = new DateTime(2026, 1, 1),
            status = "ACTIVE",
            total_score = 60
        });

        Insert.IntoTable("participant").Row(new
        {
            participant_id = "part-ip1-hoa",
            activity_id = "act-ip-001",
            employee_id = EmployeeHoaId,
            employee_name = "Nguyen Thi Hoa",
            joined_at = new DateTime(2026, 1, 2),
            status = "ACTIVE",
            total_score = 45
        });

        Insert.IntoTable("participant").Row(new
        {
            participant_id = "part-ip1-phuong",
            activity_id = "act-ip-001",
            employee_id = EmployeePhuongId,
            employee_name = "Vo Thi Phuong",
            joined_at = new DateTime(2026, 1, 2),
            status = "ACTIVE",
            total_score = 30
        });

        // Participants for act-ip-002 (Winter fitness)
        Insert.IntoTable("participant").Row(new
        {
            participant_id = "part-ip2-em",
            activity_id = "act-ip-002",
            employee_id = EmployeeEmId,
            employee_name = "Hoang Van Em",
            joined_at = new DateTime(2025, 12, 15),
            status = "ACTIVE",
            total_score = 120
        });

        Insert.IntoTable("participant").Row(new
        {
            participant_id = "part-ip2-an",
            activity_id = "act-ip-002",
            employee_id = EmployeeAnId,
            employee_name = "Nguyen Van An",
            joined_at = new DateTime(2025, 12, 16),
            status = "ACTIVE",
            total_score = 95
        });

        Insert.IntoTable("participant").Row(new
        {
            participant_id = "part-ip2-lan",
            activity_id = "act-ip-002",
            employee_id = EmployeeLanId,
            employee_name = "Le Thi Lan",
            joined_at = new DateTime(2025, 12, 18),
            status = "ACTIVE",
            total_score = 40
        });

        // =====================================================================
        // STEP 6: CREATE PARTICIPANTS FOR COMPLETED ACTIVITIES
        // =====================================================================

        // Participants for act-comp-001
        Insert.IntoTable("participant").Row(new
        {
            participant_id = "part-c1-em",
            activity_id = "act-comp-001",
            employee_id = EmployeeEmId,
            employee_name = "Hoang Van Em",
            joined_at = new DateTime(2025, 12, 1),
            status = "ACTIVE",
            total_score = 180
        });

        Insert.IntoTable("participant").Row(new
        {
            participant_id = "part-c1-an",
            activity_id = "act-comp-001",
            employee_id = EmployeeAnId,
            employee_name = "Nguyen Van An",
            joined_at = new DateTime(2025, 12, 1),
            status = "ACTIVE",
            total_score = 150
        });

        // More participants for other completed activities
        Insert.IntoTable("participant").Row(new
        {
            participant_id = "part-c2-em",
            activity_id = "act-comp-002",
            employee_id = EmployeeEmId,
            employee_name = "Hoang Van Em",
            joined_at = new DateTime(2025, 11, 1),
            status = "ACTIVE",
            total_score = 200
        });

        Insert.IntoTable("participant").Row(new
        {
            participant_id = "part-c3-em",
            activity_id = "act-comp-003",
            employee_id = EmployeeEmId,
            employee_name = "Hoang Van Em",
            joined_at = new DateTime(2025, 10, 1),
            status = "ACTIVE",
            total_score = 250
        });

        Insert.IntoTable("participant").Row(new
        {
            participant_id = "part-c4-em",
            activity_id = "act-comp-004",
            employee_id = EmployeeEmId,
            employee_name = "Hoang Van Em",
            joined_at = new DateTime(2025, 9, 1),
            status = "ACTIVE",
            total_score = 160
        });

        Insert.IntoTable("participant").Row(new
        {
            participant_id = "part-c5-em",
            activity_id = "act-comp-005",
            employee_id = EmployeeEmId,
            employee_name = "Hoang Van Em",
            joined_at = new DateTime(2025, 6, 1),
            status = "ACTIVE",
            total_score = 300
        });

        // =====================================================================
        // STEP 7: CREATE ACTIVITY LOGS FOR IN_PROGRESS ACTIVITIES
        // Focus on Hoang Van Em
        // =====================================================================

        // Logs for act-ip-001 - Hoang Van Em
        Insert.IntoTable("activity_log").Row(new
        {
            activity_log_id = "log-ip1-em-01",
            participant_id = "part-ip1-em",
            employee_name = "Hoang Van Em",
            distance = 5.5m,
            duration_minutes = 35,
            proof_url = ActivityLogProofSampleUrl,
            log_date = new DateTime(2026, 1, 5),
            status = "APPROVED",
            reviewer_id = ManagerBinhId,
            created_at = new DateTime(2026, 1, 5, 18, 30, 0)
        });

        Insert.IntoTable("activity_log").Row(new
        {
            activity_log_id = "log-ip1-em-02",
            participant_id = "part-ip1-em",
            employee_name = "Hoang Van Em",
            distance = 7.2m,
            duration_minutes = 45,
            proof_url = ActivityLogProofSampleUrl,
            log_date = new DateTime(2026, 1, 8),
            status = "APPROVED",
            reviewer_id = ManagerBinhId,
            created_at = new DateTime(2026, 1, 8, 19, 0, 0)
        });

        Insert.IntoTable("activity_log").Row(new
        {
            activity_log_id = "log-ip1-em-03",
            participant_id = "part-ip1-em",
            employee_name = "Hoang Van Em",
            distance = 6.0m,
            duration_minutes = 38,
            proof_url = ActivityLogProofSampleUrl,
            log_date = new DateTime(2026, 1, 12),
            status = "PENDING",
            created_at = new DateTime(2026, 1, 12, 18, 30, 0)
        });

        // Logs for Nguyen Van An
        Insert.IntoTable("activity_log").Row(new
        {
            activity_log_id = "log-ip1-an-01",
            participant_id = "part-ip1-an",
            employee_name = "Nguyen Van An",
            distance = 4.0m,
            duration_minutes = 28,
            proof_url = ActivityLogProofSampleUrl,
            log_date = new DateTime(2026, 1, 6),
            status = "APPROVED",
            reviewer_id = ManagerBinhId,
            created_at = new DateTime(2026, 1, 6, 17, 30, 0)
        });

        Insert.IntoTable("activity_log").Row(new
        {
            activity_log_id = "log-ip1-an-02",
            participant_id = "part-ip1-an",
            employee_name = "Nguyen Van An",
            distance = 5.5m,
            duration_minutes = 35,
            proof_url = ActivityLogProofSampleUrl,
            log_date = new DateTime(2026, 1, 10),
            status = "PENDING",
            created_at = new DateTime(2026, 1, 10, 18, 0, 0)
        });

        // Logs for act-ip-002 - Hoang Van Em
        Insert.IntoTable("activity_log").Row(new
        {
            activity_log_id = "log-ip2-em-01",
            participant_id = "part-ip2-em",
            employee_name = "Hoang Van Em",
            distance = 8.0m,
            duration_minutes = 50,
            proof_url = ActivityLogProofSampleUrl,
            log_date = new DateTime(2025, 12, 20),
            status = "APPROVED",
            reviewer_id = ManagerBinhId,
            created_at = new DateTime(2025, 12, 20, 19, 0, 0)
        });

        Insert.IntoTable("activity_log").Row(new
        {
            activity_log_id = "log-ip2-em-02",
            participant_id = "part-ip2-em",
            employee_name = "Hoang Van Em",
            distance = 10.0m,
            duration_minutes = 62,
            proof_url = ActivityLogProofSampleUrl,
            log_date = new DateTime(2025, 12, 28),
            status = "APPROVED",
            reviewer_id = ManagerBinhId,
            created_at = new DateTime(2025, 12, 28, 18, 30, 0)
        });

        // A rejected log example
        Insert.IntoTable("activity_log").Row(new
        {
            activity_log_id = "log-ip1-hoa-01",
            participant_id = "part-ip1-hoa",
            employee_name = "Nguyen Thi Hoa",
            distance = 50.0m,
            duration_minutes = 100,
            proof_url = ActivityLogProofSampleUrl,
            log_date = new DateTime(2026, 1, 7),
            status = "REJECTED",
            reject_reason = "Khoảng cách vượt quá giới hạn cho phép trong ngày",
            reviewer_id = ManagerBinhId,
            created_at = new DateTime(2026, 1, 7, 17, 0, 0)
        });

        // Approved log for Hoa
        Insert.IntoTable("activity_log").Row(new
        {
            activity_log_id = "log-ip1-hoa-02",
            participant_id = "part-ip1-hoa",
            employee_name = "Nguyen Thi Hoa",
            distance = 4.5m,
            duration_minutes = 30,
            proof_url = ActivityLogProofSampleUrl,
            log_date = new DateTime(2026, 1, 9),
            status = "APPROVED",
            reviewer_id = ManagerBinhId,
            created_at = new DateTime(2026, 1, 9, 18, 0, 0)
        });
    }

    public override void Down()
    {
        // Rollback is complex due to cleanup nature
        // Best approach: reset database if needed
    }
}
