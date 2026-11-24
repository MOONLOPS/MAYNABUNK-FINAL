using Firebase.Analytics;

namespace Maynabunk.Services
{
    public static class AnalyticsService
    {
        private static bool _enabled;

        public static void SetEnabled(bool enabled)
        {
            _enabled = enabled;
            if (_enabled)
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
        }

        public static void LogAppOpen()
        {
            if (!_enabled) return;
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventAppOpen);
        }

        public static void LogScreenView(string screenName)
        {
            if (!_enabled) return;
            FirebaseAnalytics.LogEvent(
                FirebaseAnalytics.EventScreenView,
                new Parameter(FirebaseAnalytics.ParameterScreenName, screenName ?? "unknown"));
        }

        public static void LogLogin()
        {
            if (!_enabled) return;
            FirebaseAnalytics.LogEvent(
                FirebaseAnalytics.EventLogin,
                new Parameter(FirebaseAnalytics.ParameterMethod, "email_password"));
        }

        public static void LogSignUp()
        {
            if (!_enabled) return;
            FirebaseAnalytics.LogEvent(
                FirebaseAnalytics.EventSignUp,
                new Parameter(FirebaseAnalytics.ParameterMethod, "email_password"));
        }

        public static void LogLogout()
        {
            if (!_enabled) return;
            FirebaseAnalytics.LogEvent("user_logout");
        }

        public static void LogPersonalGoalCreated(string title, long targetAmount)
        {
            if (!_enabled) return;
            FirebaseAnalytics.LogEvent(
                "personal_goal_created",
                new Parameter("goal_title", title ?? string.Empty),
                new Parameter("target_amount", targetAmount));
        }

        public static void LogPersonalDeposit(long amount, bool achieved)
        {
            if (!_enabled) return;
            FirebaseAnalytics.LogEvent(
                "personal_deposit_recorded",
                new Parameter("amount", amount),
                new Parameter("goal_achieved", achieved ? 1L : 0L));
        }

        public static void LogPersonalGoalAchieved(string title, int daysElapsed)
        {
            if (!_enabled) return;
            FirebaseAnalytics.LogEvent(
                "personal_goal_achieved",
                new Parameter("goal_title", title ?? string.Empty),
                new Parameter("days_elapsed", daysElapsed));
        }

        public static void LogGroupCreated(long targetAmount)
        {
            if (!_enabled) return;
            FirebaseAnalytics.LogEvent(
                "group_created",
                new Parameter("target_amount", targetAmount));
        }

        public static void LogGroupJoined()
        {
            if (!_enabled) return;
            FirebaseAnalytics.LogEvent("group_joined");
        }

        public static void LogGroupDepositSubmitted(long amount, bool autoConfirmed)
        {
            if (!_enabled) return;
            FirebaseAnalytics.LogEvent(
                "group_deposit_submitted",
                new Parameter("amount", amount),
                new Parameter("auto_confirmed", autoConfirmed ? 1L : 0L));
        }

        public static void LogGroupDepositReviewed(long amount, bool approved)
        {
            if (!_enabled) return;
            FirebaseAnalytics.LogEvent(
                approved ? "group_deposit_confirmed" : "group_deposit_rejected",
                new Parameter("amount", amount));
        }
    }
}
