using System;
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
                if (status == DependencyStatus.Available)
                {
                    IsReady = true;
                    HasError = false;
                    LastError = string.Empty;
                    AnalyticsService.SetEnabled(true);
                    AnalyticsService.LogAppOpen();
                    OnInitialized?.Invoke(true, string.Empty);
                }
                else
                {
                    HasError = true;
                    LastError = $"Firebase tidak tersedia ({status}). Pastikan google-services.json sudah terpasang.";
                    OnInitialized?.Invoke(false, LastError);
                }
            });
        }
    }
}
