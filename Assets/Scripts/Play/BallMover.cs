using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class BallMover : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 1.5f;

    [Header("Hit Force")]
    public float hitForce = 4f;

    [Header("Score")]
    public bool isPurple = false;

    private bool deflected = false;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // 不使用重力
        rb.useGravity = false;

        // 初始往 -Z 飛
        rb.velocity = Vector3.back * speed;

        if (isPurple)
        {
            GetComponent<Renderer>().material.color = Color.magenta;
        }
        else
        {
            Color[] colors = new Color[]
            {
                new Color(1f,0.5f,0f),
                Color.yellow,
                Color.blue,
                new Color(0.5f,0f,1f)
            };

            GetComponent<Renderer>().material.color =
                colors[Random.Range(0, colors.Length)];
        }

        Destroy(gameObject, 10f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (deflected) return;

        if (collision.gameObject.name.Contains("XRHand"))
        {
            deflected = true;

            Debug.Log("Ball deflected!");

            // 計算撥開方向
            Vector3 hitDir =
                (transform.position - collision.contacts[0].point).normalized;

            // 清除原本速度
            rb.velocity = Vector3.zero;

            // 施加力
            rb.AddForce(hitDir * hitForce, ForceMode.Impulse);

            // 計分
            if (isPurple)
            {
                ScoreManager.Instance.AddScore(-5);
                GetComponent<Renderer>().material.color = Color.red;
            }
            else
            {
                ScoreManager.Instance.AddScore(1);
                GetComponent<Renderer>().material.color = Color.green;
            }

            Destroy(gameObject, 5f);
        }

        // 如果碰到的是球且顏色為紅色或紫色，則扣10分
        if (collision.gameObject.CompareTag("Ball"))
        {
            Color ballColor = collision.gameObject.GetComponent<Renderer>().material.color;

            if (ballColor == Color.red || ballColor == Color.magenta)
            {
                ScoreManager.Instance.AddScore(-10);
                // Debug.Log("Hit a red or purple ball! -10 points.");
            }
            else
            {
                // 加5分
                ScoreManager.Instance.AddScore(5);
            }
        }
    }
}