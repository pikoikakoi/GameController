using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private float speed = 0.1f;
    [SerializeField] private Renderer bgRenderer;
    [SerializeField] private Camera cam;

    private Material mat;
    private float lastAspect;
    private float lastOrthoSize;
    private float offsetX;

    void Awake()
    {
        if (cam == null) cam = Camera.main;
        mat = bgRenderer.material; // instance material milik objek ini
    }

    void Start()
    {
        Fit();
    }

    void Update()
    {
        // sesuaikan ulang jika resolusi atau orientasi berubah
        if (!Mathf.Approximately(cam.aspect, lastAspect) ||
            !Mathf.Approximately(cam.orthographicSize, lastOrthoSize))
        {
            Fit();
        }

        // Repeat menjaga nilai tetap 0-1 agar tidak kehilangan presisi di game endless
        offsetX = Mathf.Repeat(offsetX + speed * Time.deltaTime, 1f);
        mat.mainTextureOffset = new Vector2(offsetX, 0f);
    }

    void Fit()
    {
        lastAspect = cam.aspect;
        lastOrthoSize = cam.orthographicSize;

        // ukuran area yang terlihat kamera
        float height = cam.orthographicSize * 2f;
        float width = height * cam.aspect;

        // Quad bawaan Unity berukuran 1x1, jadi scale = ukuran dunia
        Transform t = bgRenderer.transform;
        t.localScale = new Vector3(width, height, 1f);
        t.position = new Vector3(cam.transform.position.x, cam.transform.position.y, t.position.z);

        // tiling x: berapa kali texture diulang secara horizontal
        Texture tex = mat.mainTexture;
        float texAspect = (float)tex.width / tex.height;
        float screenAspect = width / height;
        mat.mainTextureScale = new Vector2(screenAspect / texAspect, 1f);
    }
}
