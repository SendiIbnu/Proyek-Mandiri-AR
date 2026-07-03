using UnityEngine;
using UnityEngine.SceneManagement;

public class MateriManager : MonoBehaviour
{
    // Tombol Kembali ke ScanAR
    public void KembaliKeScanAR()
    {
        SceneManager.LoadScene("ScanAR");
    }
}