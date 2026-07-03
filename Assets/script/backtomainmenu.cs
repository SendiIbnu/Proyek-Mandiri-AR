using UnityEngine;
using UnityEngine.SceneManagement;

public class backtomainmenu : MonoBehaviour
{
    // Fungsi untuk tombol Kembali
    public void KembaliKeMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}