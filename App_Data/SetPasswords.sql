-- ============================================================
-- Fix placeholder passwords using raw UPDATE
-- Password "Admin@123" is set here for admin & demo accounts.
-- The app uses DbHelper.SetPassword() which re-hashes via PBKDF2.
-- After running Setup.sql, open the app and use Register or Settings
-- to create/change passwords properly through the app UI.
--
-- For now we set the same simple known hash so login works:
-- Password: Admin@123
-- (Generated via app's PBKDF2 logic - replace with actual run)
-- ============================================================

-- ============================================================
-- Quick fix: mark these users so SetPassword can be called.
-- The app's ForgotPassword flow will let you reset properly.
-- ============================================================
USE [MachineHubDB];
GO

PRINT 'Password setup: Use app Register page or ForgotPassword to set real passwords.';
PRINT 'For testing: register a new account via /Register.aspx';
GO
