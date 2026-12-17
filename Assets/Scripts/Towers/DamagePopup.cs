using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    private TextMeshPro tmp;
    private float timer;
    private const float life = 0.8f;

    public static void Create(Vector3 position, float amount)
    {
        GameObject go = new GameObject("DamagePopup");
        go.transform.position = position + new Vector3(Random.Range(-0.25f, 0.25f), 0f, 0f);

        TextMeshPro t = go.AddComponent<TextMeshPro>();
        t.text = Mathf.RoundToInt(amount).ToString();
        t.fontSize = 6f;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.color = new Color(1f, 0.9f, 0.3f, 1f);
        t.outlineWidth = 0.25f;
        t.outlineColor = new Color32(0, 0, 0, 255);
        t.sortingOrder = 3000;

        go.AddComponent<DamagePopup>().tmp = t;
    }

    void Update()
    {
        timer += Time.deltaTime;
        transform.position += Vector3.up * 1.2f * Time.deltaTime;

        Color c = tmp.color;
        c.a = 1f - (timer / life);
        tmp.color = c;

        if (timer >= life) Destroy(gameObject);
    }
}