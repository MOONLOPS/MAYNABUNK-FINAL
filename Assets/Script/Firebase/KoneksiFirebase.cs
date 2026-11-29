using System;
using System.IO;
using Firebase;
using Firebase.Extensions;
using UnityEngine;

public class KoneksiFirebase : MonoBehaviour
{
    public bool Siap { get; private set; }
    public bool AdaError { get; private set; }
    public string PesanError { get; private set; } = string.Empty;

    public event Action<bool, string> OnSiap;

    public void Inisialisasi()
    {
        if (Siap)
        {
            OnSiap?.Invoke(true, string.Empty);
            return;
        }

#if UNITY_EDITOR || UNITY_STANDALONE
        string desktopJson = Path.Combine(Application.streamingAssetsPath, "google-services-desktop.json");
        string rootJson = Path.Combine(Application.dataPath, "google-services.json");
        if (!File.Exists(desktopJson) && !File.Exists(rootJson))
        {
            Siap = false;
            AdaError = true;
            PesanError = "File google-services.json belum ada di folder Assets/.";
            OnSiap?.Invoke(false, PesanError);
            return;
        }
#endif

        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                AdaError = true;
                PesanError = "Gagal memeriksa dependensi Firebase.";
                OnSiap?.Invoke(false, PesanError);
                return;
            }

            DependencyStatus status = task.Result;
            if (status != DependencyStatus.Available)
            {
                AdaError = true;
                PesanError = $"Firebase tidak tersedia ({status}). Pastikan google-services.json sudah terpasang.";
                OnSiap?.Invoke(false, PesanError);
                return;
            }

            try
            {
                FirebaseApp app = FirebaseApp.DefaultInstance;
                if (app == null)
                    throw new InvalidOperationException("FirebaseApp.DefaultInstance null.");

                Siap = true;
                AdaError = false;
                PesanError = string.Empty;
                LayananAnalitik.AturAktif(true);
                LayananAnalitik.CatatBukaAplikasi();
                OnSiap?.Invoke(true, string.Empty);
            }
            catch (Exception ex)
            {
                Siap = false;
                AdaError = true;
                PesanError = "Konfigurasi Firebase belum valid (" + ex.Message + ").";
                OnSiap?.Invoke(false, PesanError);
            }
        });
    }
}

