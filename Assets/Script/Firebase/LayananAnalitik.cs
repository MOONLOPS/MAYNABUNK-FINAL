using System;
using Firebase.Analytics;
using UnityEngine;

public static class LayananAnalitik
{
    private static bool _aktif;

    public static void AturAktif(bool aktif)
    {
        if (!aktif)
        {
            _aktif = false;
            return;
        }

        try
        {
            FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
            _aktif = true;
        }
        catch (Exception ex)
        {
            _aktif = false;
            Debug.LogWarning("[Maynabunk] Analitik nonaktif: " + ex.Message);
        }
    }

    public static void CatatBukaAplikasi()
    {
        if (!_aktif) return;
        try { FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventAppOpen); } catch { }
    }

    public static void CatatHalaman(string namaScene)
    {
        if (!_aktif) return;
        try
        {
            FirebaseAnalytics.LogEvent(
                FirebaseAnalytics.EventScreenView,
                new Parameter(FirebaseAnalytics.ParameterScreenName, namaScene ?? "unknown"));
        }
        catch { }
    }

    public static void CatatLogin()
    {
        if (!_aktif) return;
        try
        {
            FirebaseAnalytics.LogEvent(
                FirebaseAnalytics.EventLogin,
                new Parameter(FirebaseAnalytics.ParameterMethod, "email_password"));
        }
        catch { }
    }

    public static void CatatDaftar()
    {
        if (!_aktif) return;
        try
        {
            FirebaseAnalytics.LogEvent(
                FirebaseAnalytics.EventSignUp,
                new Parameter(FirebaseAnalytics.ParameterMethod, "email_password"));
        }
        catch { }
    }

    public static void CatatKeluar()
    {
        if (!_aktif) return;
        try { FirebaseAnalytics.LogEvent("user_logout"); } catch { }
    }

    public static void CatatTargetBaru(string judul, long targetNominal)
    {
        if (!_aktif) return;
        try
        {
            FirebaseAnalytics.LogEvent(
                "personal_goal_created",
                new Parameter("goal_title", judul ?? string.Empty),
                new Parameter("target_amount", targetNominal));
        }
        catch { }
    }

    public static void CatatSetoranPribadi(long nominal, bool tercapai)
    {
        if (!_aktif) return;
        try
        {
            FirebaseAnalytics.LogEvent(
                "personal_deposit_recorded",
                new Parameter("amount", nominal),
                new Parameter("goal_achieved", tercapai ? 1L : 0L));
        }
        catch { }
    }

    public static void CatatTargetTercapai(string judul, int lamaHari)
    {
        if (!_aktif) return;
        try
        {
            FirebaseAnalytics.LogEvent(
                "personal_goal_achieved",
                new Parameter("goal_title", judul ?? string.Empty),
                new Parameter("days_elapsed", lamaHari));
        }
        catch { }
    }

    public static void CatatGrupBaru(long targetNominal)
    {
        if (!_aktif) return;
        try
        {
            FirebaseAnalytics.LogEvent(
                "group_created",
                new Parameter("target_amount", targetNominal));
        }
        catch { }
    }

    public static void CatatGabungGrup()
    {
        if (!_aktif) return;
        try { FirebaseAnalytics.LogEvent("group_joined"); } catch { }
    }

    public static void CatatSetoranGrup(long nominal, bool konfirmasiOtomatis)
    {
        if (!_aktif) return;
        try
        {
            FirebaseAnalytics.LogEvent(
                "group_deposit_submitted",
                new Parameter("amount", nominal),
                new Parameter("auto_confirmed", konfirmasiOtomatis ? 1L : 0L));
        }
        catch { }
    }

    public static void CatatKonfirmasiGrup(long nominal, bool disetujui)
    {
        if (!_aktif) return;
        try
        {
            FirebaseAnalytics.LogEvent(
                disetujui ? "group_deposit_confirmed" : "group_deposit_rejected",
                new Parameter("amount", nominal));
        }
        catch { }
    }
}

