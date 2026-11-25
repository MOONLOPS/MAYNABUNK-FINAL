using System;
using System.IO;
using Firebase;
using Firebase.Extensions;
using UnityEngine;

namespace Maynabunk.Services
{
    public class FirebaseBootstrap : MonoBehaviour
    {
        public bool IsReady { get; private set; }
        public bool HasError { get; private set; }
        public string LastError { get; private set; } = string.Empty;

        public event Action<bool, string> OnInitialized;

        public void Initialize()
        {
            if (IsReady)
            {
                OnInitialized?.Invoke(true, string.Empty);
                return;
            }

#if UNITY_EDITOR || UNITY_STANDALONE
            string desktopJson = Path.Combine(Application.streamingAssetsPath, "google-services-desktop.json");
            string rootJson = Path.Combine(Application.dataPath, "google-services.json");
            if (!File.Exists(desktopJson) && !File.Exists(rootJson))
            {
                IsReady = false;
                HasError = true;
                LastError = "File google-services.json belum ada di folder Assets/.";
                OnInitialized?.Invoke(false, LastError);
                return;
            }
#endif

            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted || task.IsCanceled)
                {
                    HasError = true;
                    LastError = "Gagal memeriksa dependensi Firebase.";
                    OnInitialized?.Invoke(false, LastError);
                    return;
                }

                DependencyStatus status = task.Result;
                if (status != DependencyStatus.Available)
                {
                    HasError = true;
                    LastError = $"Firebase tidak tersedia ({status}). Pastikan google-services.json sudah terpasang.";
                    OnInitialized?.Invoke(false, LastError);
                    return;
                }

                try
                {
                    FirebaseApp app = FirebaseApp.DefaultInstance;
                    if (app == null)
                        throw new InvalidOperationException("FirebaseApp.DefaultInstance null.");

                    IsReady = true;
                    HasError = false;
                    LastError = string.Empty;
                    AnalyticsService.SetEnabled(true);
                    AnalyticsService.LogAppOpen();
                    OnInitialized?.Invoke(true, string.Empty);
                }
                catch (Exception ex)
                {
                    IsReady = false;
                    HasError = true;
                    LastError = "Konfigurasi Firebase belum valid (" + ex.Message + ").";
                    OnInitialized?.Invoke(false, LastError);
                }
            });
        }
    }
}
