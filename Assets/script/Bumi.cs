using UnityEngine;
using UnityEngine.SceneManagement;

public class MateriBumi : MonoBehaviour
{
    // Tombol menuju Materi Bumi
    public void BukaMateriBumi()
    {
        SceneManager.LoadScene("MateriBumi");
    }
}