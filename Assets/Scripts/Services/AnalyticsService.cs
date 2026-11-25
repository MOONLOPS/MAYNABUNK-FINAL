using System;
using Firebase.Analytics;
using UnityEngine;

namespace Maynabunk.Services
{
    public static class AnalyticsService
    {
        private static bool _enabled;

        public static void SetEnabled(bool enabled)
        {
            if (!enabled)
            {
                _enabled = false;
                return;
            }

            try
            {
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                _enabled = true;
            }
            catch (Exception ex)
            {
                _enabled = false;
                Debug.LogWarning("[Maynabunk] Analytics disabled: " + ex.Message);
            }
        }

        public static void LogAppOpen()
        {
            if (!_enabled) return;
            try { FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventAppOpen); } catch { }
        }

        public static void LogScreenView(string screenName)
        {
            if (!_enabled) return;
            try
            {
                FirebaseAnalytics.LogEvent(
                    FirebaseAnalytics.EventScreenView,
                    new Parameter(FirebaseAnalytics.ParameterScreenName, screenName ?? "unknown"));
            }
            catch { }
        }

        public static void LogLogin()
        {
            if (!_enabled) return;
            try
            {
                FirebaseAnalytics.LogEvent(
                    FirebaseAnalytics.EventLogin,
                    new Parameter(FirebaseAnalytics.ParameterMethod, "email_password"));
            }
            catch { }
        }

        public static void LogSignUp()
        {
            if (!_enabled) return;
            try
            {
                FirebaseAnalytics.LogEvent(
                    FirebaseAnalytics.EventSignUp,
                    new Parameter(FirebaseAnalytics.ParameterMethod, "email_password"));
            }
            catch { }
        }

        public static void LogLogout()
        {
            if (!_enabled) return;
            try { FirebaseAnalytics.LogEvent("user_logout"); } catch { }
        }

        public static void LogPersonalGoalCreated(string title, long targetAmount)
        {
            if (!_enabled) return;
            try
            {
                FirebaseAnalytics.LogEvent(
                    "personal_goal_created",
                    new Parameter("goal_title", title ?? string.Empty),
                    new Parameter("target_amount", targetAmount));
            }
            catch { }
        }

        public static void LogPersonalDeposit(long amount, bool achieved)
        {
            if (!_enabled) return;
            try
            {
                FirebaseAnalytics.LogEvent(
                    "personal_deposit_recorded",
                    new Parameter("amount", amount),
                    new Parameter("goal_achieved", achieved ? 1L : 0L));
            }
            catch { }
        }

        public static void LogPersonalGoalAchieved(string title, int daysElapsed)
        {
            if (!_enabled) return;
            try
            {
                FirebaseAnalytics.LogEvent(
                    "personal_goal_achieved",
                    new Parameter("goal_title", title ?? string.Empty),
                    new Parameter("days_elapsed", daysElapsed));
            }
            catch { }
        }

        public static void LogGroupCreated(long targetAmount)
        {
            if (!_enabled) return;
            try
            {
                FirebaseAnalytics.LogEvent(
                    "group_created",
                    new Parameter("target_amount", targetAmount));
            }
            catch { }
        }

        public static void LogGroupJoined()
        {
            if (!_enabled) return;
            try { FirebaseAnalytics.LogEvent("group_joined"); } catch { }
        }

        public static void LogGroupDepositSubmitted(long amount, bool autoConfirmed)
        {
            if (!_enabled) return;
            try
            {
                FirebaseAnalytics.LogEvent(
                    "group_deposit_submitted",
                    new Parameter("amount", amount),
                    new Parameter("auto_confirmed", autoConfirmed ? 1L : 0L));
            }
            catch { }
        }

        public static void LogGroupDepositReviewed(long amount, bool approved)
        {
            if (!_enabled) return;
            try
            {
                FirebaseAnalytics.LogEvent(
                    approved ? "group_deposit_confirmed" : "group_deposit_rejected",
                    new Parameter("amount", amount));
            }
            catch { }
        }
    }
}
