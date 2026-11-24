using System;
using System.IO;
using Maynabunk.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class CreateDreamView : MonoBehaviour
    {
        [Header("Navigation")]
        public Button BackButton;

        [Header("Image Picker")]
        public Button UploadImageButton;
        public Image PreviewImage;
        public GameObject PlaceholderGroup;
        public TMP_Text ImageStatusText;

        [Header("Inputs")]
        public TMP_InputField TitleInput;
        public TMP_InputField TargetAmountInput;
        public Button StartSavingButton;
        public TMP_Text ErrorText;

        private string _selectedImagePath = string.Empty;
        private bool _isBusy;

        public event Action OnBackClicked;
        public event Action<string, long, string> OnCreateDreamRequested;

        private void Awake()
        {
            if (BackButton != null)
                BackButton.onClick.AddListener(() => OnBackClicked?.Invoke());
            if (UploadImageButton != null)
                UploadImageButton.onClick.AddListener(HandlePickImage);
            if (StartSavingButton != null)
                StartSavingButton.onClick.AddListener(HandleSubmit);
        }

        public void ResetForm()
        {
            _selectedImagePath = string.Empty;
            _isBusy = false;
            if (TitleInput != null) TitleInput.text = string.Empty;
            if (TargetAmountInput != null) TargetAmountInput.text = string.Empty;
            if (PreviewImage != null) PreviewImage.gameObject.SetActive(false);
            if (PlaceholderGroup != null) PlaceholderGroup.SetActive(true);
            if (ImageStatusText != null) ImageStatusText.text = "Unggah Gambar";
            SetError(string.Empty);
            SetBusy(false);
        }

        public void SetBusy(bool busy)
        {
            _isBusy = busy;
            if (StartSavingButton != null) StartSavingButton.interactable = !busy;
        }

        public void SetError(string msg)
        {
            if (ErrorText == null) return;
            ErrorText.text = msg ?? string.Empty;
            ErrorText.gameObject.SetActive(!string.IsNullOrEmpty(msg));
        }

        private void HandlePickImage()
        {
#if UNITY_EDITOR
            string path = UnityEditor.EditorUtility.OpenFilePanel("Pilih Gambar Impian", "", "png,jpg,jpeg");
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                string dir = Path.Combine(Application.persistentDataPath, "dreams");
                Directory.CreateDirectory(dir);
                string dest = Path.Combine(dir, Guid.NewGuid().ToString("N") + Path.GetExtension(path));
                File.Copy(path, dest, true);
                ApplySelectedImage(dest);
                return;
            }
#endif
            // On Android runtime without native gallery plugin, allow cycling built-in dream preview or clear status.
            if (ImageStatusText != null)
                ImageStatusText.text = string.IsNullOrEmpty(_selectedImagePath)
                    ? "Gambar default siap dipakai"
                    : Path.GetFileName(_selectedImagePath);
        }

        public void ApplySelectedImage(string path)
        {
            _selectedImagePath = path ?? string.Empty;
            Sprite spr = DreamImageResolver.Resolve(_selectedImagePath);
            bool hasCustom = !string.IsNullOrEmpty(_selectedImagePath) && spr != null;

            if (PreviewImage != null)
            {
                PreviewImage.sprite = spr;
                PreviewImage.gameObject.SetActive(hasCustom);
            }
            if (PlaceholderGroup != null)
                PlaceholderGroup.SetActive(!hasCustom);
            if (ImageStatusText != null)
                ImageStatusText.text = hasCustom ? "Ganti Gambar" : "Unggah Gambar";
        }

        private void HandleSubmit()
        {
            if (_isBusy) return;

            string title = TitleInput != null ? TitleInput.text.Trim() : string.Empty;
            long target = CurrencyFormatter.ParseRupiah(TargetAmountInput != null ? TargetAmountInput.text : string.Empty);

            if (string.IsNullOrEmpty(title))
            {
                SetError("Masukkan nama barang atau impianmu.");
                return;
            }

            if (target <= 0)
            {
                SetError("Masukkan nominal harga target lebih dari Rp 0.");
                return;
            }

            SetError(string.Empty);
            OnCreateDreamRequested?.Invoke(title, target, _selectedImagePath);
        }
    }
}
