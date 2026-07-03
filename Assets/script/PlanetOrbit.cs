using UnityEngine;

public class PlanetOrbit : MonoBehaviour
{
    [Header("Pusat Orbit (Matahari)")]
    public Transform center;

    [Header("Kecepatan Revolusi")]
    public float orbitSpeed = 10f;

    void Update()
    {
        if (center == null) return;

        transform.RotateAround(
            center.position,
            Vector3.up,
            orbitSpeed * Time.deltaTime
        );
    }
}