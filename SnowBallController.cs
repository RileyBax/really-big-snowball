using TMPro;
using UnityEngine;

public class SnowBallController : MonoBehaviour
{
    
    [SerializeField] private float painted​Scale = 10000f; // how much paint = the "first" chunk of growth
    [SerializeField] private float growth = 1f;          // overall strength of the effect
    [SerializeField] private float exponent = 0.5f;
    [SerializeField] private float maxScale = 6f;        // optional hard cap

    [SerializeField] private GameObject ballAnimObj;
    [SerializeField] private Rigidbody[] fenceRB;
    [SerializeField] private GameObject arrowObj;
    [SerializeField] private GameObject arrowInd;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private TextMeshProUGUI cText;
    private int cCount = 0;

    void Start()
    {
        
        LeanTween.moveLocalY(arrowInd, 1f, 3f)
        .setLoopPingPong()
        .setEaseInOutSine();

    }

    void Update()
    {
        arrowObj.transform.position = transform.position + new Vector3(0, 1f, 0);
    }

    public void UpdateSize(float v)
    {
        float s = 1f + growth * Mathf.Pow(v / paintedScale, exponent);
        //s = Mathf.Min(s, maxScale);

        transform.GetChild(0).localScale = Vector3.one * s;

        if(arrowObj.activeSelf && transform.GetChild(0).localScale.x > 1.25f) arrowObj.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {

        if(other.gameObject.layer == 13)
        {
            
            AudioManager.Instance.Play("collectable");

            cCount++;
            cText.text = cCount + "/6";

            if(cCount == 1) MusicManager.Instance.PlaySong();
            
            Destroy(other.gameObject);

        }
        else{

            ballAnimObj.SetActive(true);
            MusicManager.Instance.FadeOut();
            //gameObject.SetActive(false);

        }
    }

    void OnCollisionEnter(Collision collision)
    {
        
        if(collision.gameObject.layer == 11 && transform.GetChild(0).localScale.x > 10)
        {
            
            foreach(Rigidbody rb in fenceRB) {
                rb.isKinematic = false;
                Physics.IgnoreCollision(rb.gameObject.GetComponent<Collider>(), transform.GetChild(0).GetComponent<Collider>());
                Physics.IgnoreCollision(rb.gameObject.GetComponent<Collider>(), PlayerController.Instance.GetComponent<Collider>());
                AudioManager.Instance.Play("fence" + Random.Range(1, 4));
            }

        }

        if(rb.linearVelocity.magnitude > 3f && collision.gameObject.layer != 11) AudioManager.Instance.Play("impact" + Random.Range(1, 4));

    }

}
