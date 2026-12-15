using UnityEngine;

public class Tracer : MonoBehaviour
{
    private LineRenderer line;
    private Vector3 startPoint;
    private Vector3 endPoint;
    private float speed = 100f; // سرعة تحرك الخط
    private float progress = 0;

    public void SetPositions(Vector3 start, Vector3 end)
    {
        line = GetComponent<LineRenderer>();
        startPoint = start;
        endPoint = end;
        line.SetPosition(0, start);
        line.SetPosition(1, start); // في البداية البداية والنهاية في نفس المكان
    }

    void Update()
    {
        progress += Time.deltaTime * speed;
        // تحريك نقطة نهاية الخط باتجاه الهدف
        line.SetPosition(1, Vector3.Lerp(startPoint, endPoint, progress));

        // تحريك نقطة البداية لتلحق بالنهاية (تأثير السهم)
        if (progress > 0.1f)
        {
            line.SetPosition(0, Vector3.Lerp(startPoint, endPoint, progress - 0.1f));
        }

        if (progress >= 1.1f) Destroy(gameObject);
    }
}