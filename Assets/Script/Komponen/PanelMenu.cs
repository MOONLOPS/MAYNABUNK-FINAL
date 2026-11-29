using System;
using UnityEngine;
using UnityEngine.UI;

public class PanelMenu : MonoBehaviour
{
    public GameObject Panel;
    public Animator AnimatorMenu;
    public Button TombolLatar;
    public Button TombolTutup;
    public Text TeksNama;
    public Text TeksEmail;
    public Button TombolBeranda;
    public Button TombolTabunganku;
    public Button TombolTabunganBersama;
    public Button TombolTambahImpian;
    public Button TombolBuatGabungGrup;
    public Button TombolKeluar;

    public event Action OnKeBeranda;
    public event Action OnKeTabunganku;
    public event Action OnKeTabunganBersama;
    public event Action OnKeTambahImpian;
    public event Action OnKeBuatGabungGrup;
    public event Action OnKeluar;

    private void Awake()
    {
        if (TombolLatar != null)
            TombolLatar.onClick.AddListener(TutupMenu);
        if (TombolTutup != null)
            TombolTutup.onClick.AddListener(TutupMenu);

        AturTombol(TombolBeranda, () => OnKeBeranda?.Invoke());
        AturTombol(TombolTabunganku, () => OnKeTabunganku?.Invoke());
        AturTombol(TombolTabunganBersama, () => OnKeTabunganBersama?.Invoke());
        AturTombol(TombolTambahImpian, () => OnKeTambahImpian?.Invoke());
        AturTombol(TombolBuatGabungGrup, () => OnKeBuatGabungGrup?.Invoke());
        AturTombol(TombolKeluar, () => OnKeluar?.Invoke());
    }

    public void AturProfil(string nama, string email)
    {
        if (TeksNama != null)
            TeksNama.text = string.IsNullOrWhiteSpace(nama) ? "Penabung" : nama.Trim();
        if (TeksEmail != null)
            TeksEmail.text = email ?? string.Empty;
    }

    public void BukaMenu()
    {
        if (Panel != null)
            Panel.SetActive(true);
        if (AnimatorMenu != null)
            AnimatorMenu.SetBool("open", true);
    }

    public void TutupMenu()
    {
        if (AnimatorMenu != null)
            AnimatorMenu.SetBool("open", false);
    }

    public void TutupLangsung()
    {
        if (AnimatorMenu != null)
            AnimatorMenu.SetBool("open", false);
        if (Panel != null)
            Panel.SetActive(false);
    }

    private void AturTombol(Button tombol, Action aksi)
    {
        if (tombol == null) return;
        tombol.onClick.AddListener(() =>
        {
            TutupLangsung();
            aksi?.Invoke();
        });
    }
}

