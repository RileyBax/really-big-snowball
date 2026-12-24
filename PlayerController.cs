using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{

    public static PlayerController Instance;

    [SerializeField] private Rigidbody rb;
    [SerializeField] private GameObject playerMesh;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private GameObject[] hands;
    [SerializeField] private LayerMask snowBallLayer;
    private Vector3[] handStartPos = new Vector3[2];
    [SerializeField] private float pushForce = 100f;
    private float[] pushTime = new float[2];
    private float stepTimer = 0.5f;
    private float pullTimer = 0f;
    [SerializeField] private Image fadePanel;

    void Awake()
    {

        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;

        RenderSettings.skybox.SetFloat("_Exposure", 1);

        LeanTween.value(1, 0, 4f)
        .setEaseInCubic()
        .setOnUpdate((float v) =>
        {
            fadePanel.color = new Color(0,0,0,v);
        });

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        handStartPos[0] = hands[0].transform.localPosition;
        handStartPos[1] = hands[1].transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {

        Vector3 camRot = Camera.main.transform.rotation.eulerAngles;
        camRot.x = 0;
        camRot.z = 0;

        playerMesh.transform.rotation = Quaternion.Euler(camRot);

        InputUpdate();
        ClickUpdate();

    }

    private void ClickUpdate()
    {

        CheckMouseClick(0);
        CheckMouseClick(1);

        CheckInteract();

    }

    private void CheckInteract()
    {

        if (Input.GetKeyDown(KeyCode.E) && pullTimer <= 0)
        {

            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.value);

            if (Physics.Raycast(Camera.main.transform.position, ray.direction, out RaycastHit hit, 5f, snowBallLayer))
            {

                hit.transform.GetComponent<Rigidbody>().AddForce(-playerMesh.transform.forward * 200f, ForceMode.Impulse);

                AudioManager.Instance.Play("sand" + UnityEngine.Random.Range(1, 5));
                pullTimer = 2f;

            }

        }

        pullTimer -= Time.deltaTime;

    }

    private void CheckMouseClick(int button)
    {

        if (Input.GetMouseButtonDown(button))
        {

            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.value);

            if (Physics.Raycast(Camera.main.transform.position, ray.direction, out RaycastHit hit, 5f, snowBallLayer))
            {

                hands[button].transform.parent = hit.transform;
                hands[button].transform.localPosition = hit.transform.InverseTransformPoint(hit.point) * 1.25f;
                pushTime[button] = 0.5f;

                AudioManager.Instance.Play("sand" + UnityEngine.Random.Range(1, 5));

            }

        }

        if (Input.GetMouseButton(button) && hands[button].transform.parent.gameObject.layer == 6)
        {

            Vector3 pushDir = hands[button].transform.position - transform.position;
            pushDir.y = 0;
            pushDir.Normalize();

            hands[button].transform.parent.GetComponent<Rigidbody>().AddForce(pushDir * pushForce * Time.deltaTime);

            pushTime[button] = math.max(0, pushTime[button] - Time.deltaTime);

        }

        if (Input.GetMouseButtonUp(button) && hands[button].transform.parent.gameObject.layer == 6 || pushTime[button] <= 0f)
        {

            hands[button].transform.parent = Camera.main.transform;
            hands[button].transform.localPosition = handStartPos[button];

        }

    }

    private void InputUpdate()
    {

        Vector3 moveDir = new Vector3();

        if (Input.GetKey(KeyCode.W)) moveDir += playerMesh.transform.forward;
        if (Input.GetKey(KeyCode.A)) moveDir -= playerMesh.transform.right;
        if (Input.GetKey(KeyCode.S)) moveDir -= playerMesh.transform.forward;
        if (Input.GetKey(KeyCode.D)) moveDir += playerMesh.transform.right;

        if (moveDir.magnitude > 0.1f)
        {
            rb.AddForce((moveDir.normalized * Time.deltaTime * moveSpeed));

            if(rb.linearVelocity.magnitude > 0.25f) stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                AudioManager.Instance.Play("gravel" + UnityEngine.Random.Range(1, 5));
                stepTimer = 0.5f;
            }

        }

    }

    void OnApplicationQuit()
    {
        RenderSettings.skybox.SetFloat("_Exposure", 1);
        RenderSettings.skybox.SetFloat("_AtmosphereThickness", 1.31f);
    }

}
