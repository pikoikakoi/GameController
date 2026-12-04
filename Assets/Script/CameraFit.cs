using UnityEngine;

[DefaultExecutionOrder(-100)] // jalan lebih dulu dari script lain
[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    [SerializeField] private float minWorldWidth = 10f;   // lebar minimum yang selalu terlihat
    [SerializeField] private float minWorldHeight = 5.6f; // tinggi minimum yang selalu terlihat

    private Camera cam;
    private float lastAspect;

    void Awake()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        Apply();
    }

    void Update()
    {
        // sesuaikan lagi jika orientasi atau resolusi berubah
        if (!Mathf.Approximately(cam.aspect, lastAspect))
            Apply();
    }

    void Apply()
    {
        lastAspect = cam.aspect;

        float sizeByHeight = minWorldHeight * 0.5f;
        float sizeByWidth = minWorldWidth / (2f * cam.aspect);

        // ambil yang lebih besar, sehingga kedua minimum selalu terpenuhi
        cam.orthographicSize = Mathf.Max(sizeByHeight, sizeByWidth);
    }
}