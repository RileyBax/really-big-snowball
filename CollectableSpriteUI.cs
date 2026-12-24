using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CollectableSpriteUI : MonoBehaviour
{
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private Image spriteRenderer;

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
