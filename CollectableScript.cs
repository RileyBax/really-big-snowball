using System.Collections;
using UnityEngine;

public class CollectableScript : MonoBehaviour
{

    [SerializeField] private Sprite[] sprites;
    [SerializeField] private SpriteRenderer spriteRenderer;

    void Start()
    {

        StartCoroutine(SpriteAnim());

    }

    IEnumerator SpriteAnim()
    {

        int c = 1;

        while (true)
        {
            
            yield return new WaitForSeconds(0.2f);

            spriteRenderer.sprite = sprites[c % sprites.Length];

            c++;

        }

    }

}
