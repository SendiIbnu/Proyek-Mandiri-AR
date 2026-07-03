using UnityEngine;

public class Close : MonoBehaviour
{
    // Dipanggil saat tombol Exit ditekan
    public void ExitGame()
    {
        Debug.Log("Aplikasi Ditutup");

#if UNITY_EDITOR
        // Jika dijalankan dari Unity Editor
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // Jika dijalankan sebagai APK Android atau EXE
        Application.Quit();
#endif
    }
}