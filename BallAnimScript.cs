using System.Collections;
using TMPro;
using UnityEngine;

public class BallAnimScript : MonoBehaviour
{
    
    [SerializeField] private GameObject ball;
    [SerializeField] private GameObject pile;
    [SerializeField] private ParticleSystem snowBurst;
    [SerializeField] private GameObject fire;
    [SerializeField] private Light sceneLight;
    [SerializeField] private GameObject[] tree;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private RectTransform uiGroup;
    [SerializeField] private TextMeshProUGUI message;
    [SerializeField] private GameObject sun;
    [SerializeField] private AudioClip clip;

    void Start()
    {
        
        StartCoroutine(TreeAnim());

        LeanTween.value(gameObject, 1, 0.1f, 15f)
        .setEaseInOutCubic()
        .setOnUpdate((float v) =>
        {
            RenderSettings.skybox.SetFloat("_Exposure", v);
        });

        LeanTween.value(gameObject, 1.31f, 0.1f, 15f)
        .setEaseInOutCubic()
        .setOnUpdate((float v) =>
        {
            RenderSettings.skybox.SetFloat("_AtmosphereThickness", v);
        });

        LeanTween.value(gameObject, 2, 0.1f, 15f)
        .setEaseInOutCubic()
        .setOnUpdate((float v) =>
        {
            sceneLight.intensity = v;
        });

        LeanTween.moveY(sun, -60f, 15f)
        .setEaseInOutCubic();

    }

    IEnumerator TreeAnim()
    {
        
        for(int i = 0; i < tree.Length; i++)
        {
            
            yield return new WaitForSeconds(Random.Range(0.25f, 0.75f));

            LeanTween.rotateX(tree[i], Random.Range(10f, 15f), 0.75f)
            .setEaseOutElastic();
            
            audioSource.PlayOneShot(clip);

            if(i == tree.Length - 3){

                LeanTween.move(gameObject, new Vector3(-0.8f,-20.62f, 103f), 4f)
                .setEaseInCubic()
                .setOnComplete(() =>
                {

                    audioSource.Play();
                    
                    snowBurst.Play();

                    ball.SetActive(false);
                    pile.SetActive(true);

                    StartCoroutine(Fire());

                });

            }

        }

    }

    IEnumerator Fire()
    {
        
        yield return new WaitForSeconds(5f);

        fire.SetActive(true);

        yield return new WaitForSeconds(5f);

        LeanTween.move(uiGroup, Vector2.zero, 3f)
        .setEaseInOutSine()
        .setOnComplete(() =>
        {
            message.gameObject.SetActive(true);
        });

    }

    void OnApplicationQuit()
    {
        //RenderSettings.skybox.SetFloat("_Exposure", 1f);
    }

}
