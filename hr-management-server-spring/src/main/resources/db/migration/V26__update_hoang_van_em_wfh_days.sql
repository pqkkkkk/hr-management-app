-- Update WFH days for Hoang Van Em
-- Employee created in V3__insert_profile_sample_data.sql
-- user_id: u5e6f7a8-c9d0-1234-ef01-345678901234

UPDATE user_table
SET
    max_wfh_days = 10,
    remaining_wfh_days = 2,
    updated_at = CURRENT_TIMESTAMP
WHERE
    user_id = 'u5e6f7a8-c9d0-1234-ef01-345678901234';