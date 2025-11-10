using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarAnimator : MonoBehaviour
{
    public float swapSpeed = 0.2f;
    public Color normal = Color.white;
    public Color compare = Color.yellow;
    public Color swap = Color.red;
    public Color sorted = Color.green;

    // Đổi màu cột
    public void SetColor(GameObject bar, Color color)
    {
        var renderer = bar.GetComponent<SpriteRenderer>();
        if (renderer != null)
            renderer.color = color;
    }

    // Hoán đổi cột dựa theo chỉ số trong danh sách
    public IEnumerator Swap(List<GameObject> bars, int i, int j, Func<int, float> GetX)
    {
        GameObject barA = bars[i];
        GameObject barB = bars[j];

        Vector3 posA = barA.transform.localPosition;
        Vector3 posB = barB.transform.localPosition;

        float elapsed = 0f;
        while (elapsed < swapSpeed)
        {
            float t = elapsed / swapSpeed;
            barA.transform.localPosition = Vector3.Lerp(posA, new Vector3(GetX(j), posA.y, posA.z), t);
            barB.transform.localPosition = Vector3.Lerp(posB, new Vector3(GetX(i), posB.y, posB.z), t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Hoán vị trong danh sách
        barA.transform.localPosition = new Vector3(GetX(j), posA.y, posA.z);
        barB.transform.localPosition = new Vector3(GetX(i), posB.y, posB.z);

        var temp = bars[i];
        bars[i] = bars[j];
        bars[j] = temp;
    }

    public IEnumerator WaitShort()
    {
        yield return new WaitForSeconds(0.05f);
    }
}
    