using FluentMigrator;

namespace HrManagement.Api.Data.Migrations;

/// <summary>
/// Cleans up old test data and creates proper sample data for Reward module
/// that matches the user profiles from Spring server.
/// 
/// This migration is SKIPPED in Testing environment to preserve test data.
/// Applied in: Development, Production (Docker, GCP)
/// 
/// User ID Mapping (from Spring Profile):
/// - u2b3c4d5-f6a7-8901-bcde-f12345678901 = Tran Thi Binh (MANAGER)
/// - u1a2b3c4-e5f6-7890-abcd-ef1234567890 = Nguyen Van An (EMPLOYEE)
/// - u5e6f7a8-c9d0-1234-ef01-345678901234 = Hoang Van Em (EMPLOYEE)
/// - u8b9c0d1-f2a3-4567-1234-678901234567 = Nguyen Thi Hoa (EMPLOYEE)
/// - u6f7a8b9-d0e1-2345-f012-456789012345 = Vo Thi Phuong (EMPLOYEE)
/// - u0d1e2f3-b4c5-6789-3456-890123456789 = Le Thi Lan (EMPLOYEE)
/// - u3c4d5e6-a7b8-9012-cdef-123456789012 = Le Van Cuong (HR)
/// - u7a8b9c0-e1f2-3456-0123-567890123456 = Bui Van Giang (ADMIN)
/// </summary>
[Migration(20260114190100)]
public class M202601_019_CleanupAndFixRewardSampleData : Migration
{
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
        // Delete in correct order due to foreign key constraints

        // Delete old transactions that reference old wallets
        Execute.Sql(@"
            DELETE FROM item_in_transaction 
            WHERE transaction_id IN (
                SELECT point_transaction_id FROM point_transaction 
                WHERE source_wallet_id LIKE 'wallet-%' 
                   OR destination_wallet_id LIKE 'wallet-%'
                   OR source_wallet_id LIKE 'wallet-prod-%'
                   OR destination_wallet_id LIKE 'wallet-prod-%'
            );
        ");

        Execute.Sql(@"
            DELETE FROM point_transaction 
            WHERE source_wallet_id LIKE 'wallet-%' 
               OR destination_wallet_id LIKE 'wallet-%'
               OR source_wallet_id LIKE 'wallet-prod-%'
               OR destination_wallet_id LIKE 'wallet-prod-%'
               OR point_transaction_id LIKE 'tx-%'
               OR point_transaction_id LIKE 'tx-prod-%';
        ");

        // Delete old wallets with fake user IDs
        Execute.Sql(@"
            DELETE FROM user_wallet 
            WHERE user_id LIKE 'manager-%' 
               OR user_id LIKE 'employee-%'
               OR user_wallet_id LIKE 'wallet-%'
               OR user_wallet_id LIKE 'wallet-prod-%';
        ");

        // Delete old policies
        Execute.Sql(@"
            DELETE FROM reward_program_policy 
            WHERE policy_id LIKE 'policy-%'
               OR policy_id LIKE 'policy-prod-%';
        ");

        // Delete old items
        Execute.Sql(@"
            DELETE FROM reward_item 
            WHERE reward_item_id LIKE 'item-%'
               OR reward_item_id LIKE 'item-prod-%';
        ");

        // Delete old programs
        Execute.Sql(@"
            DELETE FROM reward_program 
            WHERE reward_program_id LIKE 'program-%';
        ");

        // =====================================================================
        // STEP 2: CREATE NEW REWARD PROGRAMS
        // =====================================================================

        // Active program: January 2026
        Insert.IntoTable("reward_program").Row(new
        {
            reward_program_id = "rp-2026-q1-active",
            name = "Chương trình Thưởng Q1 2026",
            description = "Chương trình thưởng điểm nhân viên quý 1 năm 2026. Tích điểm để nhận những phần quà hấp dẫn!",
            start_date = new DateTime(2026, 1, 1),
            end_date = new DateTime(2026, 1, 31),
            status = "ACTIVE",
            default_giving_budget = 150,
            banner_url = "https://storage.googleapis.com/hr-management-bucket/reward-program-banner.jpeg"
        });

        // Inactive program for history
        Insert.IntoTable("reward_program").Row(new
        {
            reward_program_id = "rp-2025-q4-inactive",
            name = "Chương trình Thưởng Q4 2025",
            description = "Chương trình thưởng điểm quý 4 năm 2025 đã kết thúc.",
            start_date = new DateTime(2025, 10, 1),
            end_date = new DateTime(2025, 12, 31),
            status = "INACTIVE",
            default_giving_budget = 100,
            banner_url = (string?)null
        });

        // =====================================================================
        // STEP 3: CREATE REWARD ITEMS FOR ACTIVE PROGRAM
        // =====================================================================

        Insert.IntoTable("reward_item").Row(new
        {
            reward_item_id = "ri-001-binh-nuoc",
            program_id = "rp-2026-q1-active",
            name = "Bình nước giữ nhiệt cao cấp",
            required_points = 20f,
            quantity = 20,
            image_url = "https://storage.googleapis.com/hr-management-bucket/reward-item-1-binh-nuoc.jpg"
        });

        Insert.IntoTable("reward_item").Row(new
        {
            reward_item_id = "ri-002-voucher-200k",
            program_id = "rp-2026-q1-active",
            name = "Voucher ăn uống 200K",
            required_points = 10f,
            quantity = 15,
            image_url = "https://storage.googleapis.com/hr-management-bucket/reward-item-2-200k.jpg"
        });

        // =====================================================================
        // STEP 4: CREATE REWARD POLICIES
        // =====================================================================

        Insert.IntoTable("reward_program_policy").Row(new
        {
            policy_id = "rpp-001-overtime",
            program_id = "rp-2026-q1-active",
            policy_type = "OVERTIME",
            calculation_period = "WEEKLY",
            unit_value = 30,
            points_per_unit = 10,
            is_active = true
        });

        Insert.IntoTable("reward_program_policy").Row(new
        {
            policy_id = "rpp-002-not-late",
            program_id = "rp-2026-q1-active",
            policy_type = "NOT_LATE",
            calculation_period = "WEEKLY",
            unit_value = 1,
            points_per_unit = 15,
            is_active = true
        });

        Insert.IntoTable("reward_program_policy").Row(new
        {
            policy_id = "rpp-003-full-attendance",
            program_id = "rp-2026-q1-active",
            policy_type = "FULL_ATTENDANCE",
            calculation_period = "WEEKLY",
            unit_value = 1,
            points_per_unit = 20,
            is_active = true
        });

        // =====================================================================
        // STEP 5: CREATE USER WALLETS FOR ACTIVE PROGRAM
        // Using real user IDs from Spring Profile
        // =====================================================================

        // Manager: Tran Thi Binh (with giving_budget)
        Insert.IntoTable("user_wallet").Row(new
        {
            user_wallet_id = "uw-binh-active",
            user_id = "u2b3c4d5-f6a7-8901-bcde-f12345678901",
            user_name = "Tran Thi Binh",
            program_id = "rp-2026-q1-active",
            personal_point = 50,
            giving_budget = 150
        });

        // Employee: Hoang Van Em (main demo account)
        Insert.IntoTable("user_wallet").Row(new
        {
            user_wallet_id = "uw-em-active",
            user_id = "u5e6f7a8-c9d0-1234-ef01-345678901234",
            user_name = "Hoang Van Em",
            program_id = "rp-2026-q1-active",
            personal_point = 650,
            giving_budget = 0
        });

        // Employee: Nguyen Van An
        Insert.IntoTable("user_wallet").Row(new
        {
            user_wallet_id = "uw-an-active",
            user_id = "u1a2b3c4-e5f6-7890-abcd-ef1234567890",
            user_name = "Nguyen Van An",
            program_id = "rp-2026-q1-active",
            personal_point = 320,
            giving_budget = 0
        });

        // Employee: Nguyen Thi Hoa
        Insert.IntoTable("user_wallet").Row(new
        {
            user_wallet_id = "uw-hoa-active",
            user_id = "u8b9c0d1-f2a3-4567-1234-678901234567",
            user_name = "Nguyen Thi Hoa",
            program_id = "rp-2026-q1-active",
            personal_point = 180,
            giving_budget = 0
        });

        // Employee: Vo Thi Phuong
        Insert.IntoTable("user_wallet").Row(new
        {
            user_wallet_id = "uw-phuong-active",
            user_id = "u6f7a8b9-d0e1-2345-f012-456789012345",
            user_name = "Vo Thi Phuong",
            program_id = "rp-2026-q1-active",
            personal_point = 240,
            giving_budget = 0
        });

        // Employee: Le Thi Lan
        Insert.IntoTable("user_wallet").Row(new
        {
            user_wallet_id = "uw-lan-active",
            user_id = "u0d1e2f3-b4c5-6789-3456-890123456789",
            user_name = "Le Thi Lan",
            program_id = "rp-2026-q1-active",
            personal_point = 75,
            giving_budget = 0
        });

        // HR: Le Van Cuong (also can give points)
        Insert.IntoTable("user_wallet").Row(new
        {
            user_wallet_id = "uw-cuong-active",
            user_id = "u3c4d5e6-a7b8-9012-cdef-123456789012",
            user_name = "Le Van Cuong",
            program_id = "rp-2026-q1-active",
            personal_point = 0,
            giving_budget = 100
        });

        // Admin: Bui Van Giang
        Insert.IntoTable("user_wallet").Row(new
        {
            user_wallet_id = "uw-giang-active",
            user_id = "u7a8b9c0-e1f2-3456-0123-567890123456",
            user_name = "Bui Van Giang",
            program_id = "rp-2026-q1-active",
            personal_point = 0,
            giving_budget = 150
        });

        // =====================================================================
        // STEP 6: CREATE POINT TRANSACTIONS (15 transactions)
        // Focus on Hoang Van Em and Tran Thi Binh
        // =====================================================================

        // GIFT transactions: Tran Thi Binh -> Hoang Van Em
        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-001",
            type = "GIFT",
            amount = 50f,
            source_wallet_id = "uw-binh-active",
            destination_wallet_id = "uw-em-active",
            created_at = new DateTime(2026, 1, 5, 10, 0, 0)
        });

        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-002",
            type = "GIFT",
            amount = 30f,
            source_wallet_id = "uw-binh-active",
            destination_wallet_id = "uw-em-active",
            created_at = new DateTime(2026, 1, 7, 14, 30, 0)
        });

        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-003",
            type = "GIFT",
            amount = 25f,
            source_wallet_id = "uw-binh-active",
            destination_wallet_id = "uw-an-active",
            created_at = new DateTime(2026, 1, 8, 9, 0, 0)
        });

        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-004",
            type = "GIFT",
            amount = 40f,
            source_wallet_id = "uw-binh-active",
            destination_wallet_id = "uw-hoa-active",
            created_at = new DateTime(2026, 1, 9, 15, 0, 0)
        });

        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-005",
            type = "GIFT",
            amount = 35f,
            source_wallet_id = "uw-binh-active",
            destination_wallet_id = "uw-em-active",
            created_at = new DateTime(2026, 1, 10, 11, 0, 0)
        });

        // POLICY_REWARD transactions for Hoang Van Em
        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-006",
            type = "POLICY_REWARD",
            amount = 60f,
            source_wallet_id = (string?)null,
            destination_wallet_id = "uw-em-active",
            created_at = new DateTime(2026, 1, 6, 8, 0, 0)
        });

        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-007",
            type = "POLICY_REWARD",
            amount = 45f,
            source_wallet_id = (string?)null,
            destination_wallet_id = "uw-em-active",
            created_at = new DateTime(2026, 1, 13, 8, 0, 0)
        });

        // POLICY_REWARD for other employees
        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-008",
            type = "POLICY_REWARD",
            amount = 40f,
            source_wallet_id = (string?)null,
            destination_wallet_id = "uw-an-active",
            created_at = new DateTime(2026, 1, 6, 8, 0, 0)
        });

        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-009",
            type = "POLICY_REWARD",
            amount = 30f,
            source_wallet_id = (string?)null,
            destination_wallet_id = "uw-hoa-active",
            created_at = new DateTime(2026, 1, 6, 8, 0, 0)
        });

        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-010",
            type = "POLICY_REWARD",
            amount = 35f,
            source_wallet_id = (string?)null,
            destination_wallet_id = "uw-phuong-active",
            created_at = new DateTime(2026, 1, 6, 8, 0, 0)
        });

        // EXCHANGE transaction for Hoang Van Em (redeem reward)
        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-011",
            type = "EXCHANGE",
            amount = 200f,
            source_wallet_id = (string?)null,
            destination_wallet_id = "uw-em-active",
            created_at = new DateTime(2026, 1, 11, 16, 0, 0)
        });

        Insert.IntoTable("item_in_transaction").Row(new
        {
            item_in_transaction_id = "iit-001",
            transaction_id = "ptx-011",
            reward_item_id = "ri-001-binh-nuoc",
            quantity = 1,
            total_points = 200
        });

        // More GIFT transactions
        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-012",
            type = "GIFT",
            amount = 20f,
            source_wallet_id = "uw-binh-active",
            destination_wallet_id = "uw-phuong-active",
            created_at = new DateTime(2026, 1, 12, 10, 0, 0)
        });

        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-013",
            type = "GIFT",
            amount = 15f,
            source_wallet_id = "uw-binh-active",
            destination_wallet_id = "uw-lan-active",
            created_at = new DateTime(2026, 1, 12, 14, 0, 0)
        });

        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-014",
            type = "GIFT",
            amount = 45f,
            source_wallet_id = "uw-binh-active",
            destination_wallet_id = "uw-em-active",
            created_at = new DateTime(2026, 1, 13, 16, 0, 0)
        });

        Insert.IntoTable("point_transaction").Row(new
        {
            point_transaction_id = "ptx-015",
            type = "GIFT",
            amount = 25f,
            source_wallet_id = "uw-cuong-active",
            destination_wallet_id = "uw-em-active",
            created_at = new DateTime(2026, 1, 14, 9, 30, 0)
        });
    }

    public override void Down()
    {
        // Rollback is complex due to cleanup nature
        // Best approach: reset database if needed
    }
}
