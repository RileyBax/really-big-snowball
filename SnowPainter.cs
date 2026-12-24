using System;
using UnityEngine;

public class SnowPainter : MonoBehaviour
{

    // render texture
    [SerializeField] private RenderTexture rt;
    // texture2d brush
    [SerializeField] private Texture2D brush;
    // objects that will create trails
    [SerializeField] private Transform[] trailObj;
    // brush size
    [SerializeField] private float brushSize = 0.3f;
    [SerializeField] private float size = 20f;
    private float snowBallPainted = 0f;
    private Texture2D readTex;
    [SerializeField] private SnowBallController snowBall;

    void Start()
    {
        //rt wrapmode clamp
        rt.wrapMode = TextureWrapMode.Clamp;
        // rt filtermode point
        rt.filterMode = FilterMode.Point;

        Shader.SetGlobalTexture("_GlobalEffectRT", rt);
        Shader.SetGlobalFloat("_OrthographicCamSize", size / 2f);
        Shader.SetGlobalVector("_Position", Vector3.zero);

    }

    void LateUpdate()
    {

        // set active render texture
        RenderTexture.active = rt;
        // push matrix gl
        GL.PushMatrix();
        // gl load pixel matrix 0 rt width 0 rt height
        GL.LoadPixelMatrix(0, rt.width, 0, rt.height);

        float brushCenter = brushSize / size * rt.width;


        // iterate through trail objects
        foreach (Transform obj in trailObj)
        {

            // object position / size of whole area + 0.5 for center of UV, * by rt width
            float px = (obj.position.x / size + 0.5f) * rt.width;
            float py = (obj.position.z / size + 0.5f) * rt.height;

            if (obj.gameObject.layer == 6)
            {
                brushCenter += snowBall.transform.GetChild(0).localScale.magnitude * 3;
            }

            Rect brushSize = new Rect(px - brushCenter, py - brushCenter, brushCenter * 2f, brushCenter * 2f);

            Color[] before = null;
            RectInt area = default;

            if (obj.gameObject.layer == 6)
            {

                area = ClampToRT(brushSize);
                if (area.width > 0 && area.height > 0) before = ReadArea(area);

            }

            // draw graphics texture, new rectangle, px and py minus brush size offset, then size of brush
            Graphics.DrawTexture(brushSize, brush);

            if (before != null)
            {

                Color[] after = ReadArea(area);
                for (int i = 0; i < after.Length; i++) snowBallPainted += after[i].g - before[i].g;

                snowBall.UpdateSize(snowBallPainted);

            }

        }

        // pop gl matrix
        GL.PopMatrix();
        // active rendertexture to null
        RenderTexture.active = null;

    }

    private RectInt ClampToRT(Rect r)
    {

        int x0 = Mathf.Max(0, Mathf.FloorToInt(r.xMin));
        int y0 = Mathf.Max(0, Mathf.FloorToInt(r.yMin));
        int x1 = Mathf.Min(rt.width, Mathf.CeilToInt(r.xMax));
        int y1 = Mathf.Min(rt.height, Mathf.CeilToInt(r.yMax));

        return new RectInt(x0, y0, Mathf.Max(0, x1 - x0), Mathf.Max(0, y1 - y0));

    }

    private Color[] ReadArea(RectInt a)
    {
        if (readTex == null || readTex.width < a.width || readTex.height < a.height)
            readTex = new Texture2D(a.width, a.height, TextureFormat.RGBA32, false);

        readTex.ReadPixels(new Rect(a.x, a.y, a.width, a.height), 0, 0, false);
        return readTex.GetPixels(0, 0, a.width, a.height); // returns a fresh array
    }

}
