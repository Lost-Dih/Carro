using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
  public float speed = 10f;
  public float turnSpeed = 3f;
  public float boostMultiplier = 2f;
  public float scaleStep = 0.2f; // quanto o tamanho muda
  public Color[] colors;

  private Rigidbody rb;
  private Renderer rend;
  private int colorIndex = 0;

  void Awake()
  {
    rb = GetComponent<Rigidbody>();
    rend = GetComponent<Renderer>();
  }

  void Update()
  {
    float h = Input.GetAxis("Horizontal");
    float v = Input.GetAxis("Vertical");

    // Movimento
    Vector3 move = transform.forward * v * speed * Time.fixedDeltaTime;
    rb.MovePosition(rb.position + move);

    // Rotação (Se estiver a mover)
    if (Mathf.Abs(v) > 0.01f)
    {
      float direction = v > 0 ? 1f : -1f;
      Quaternion deltaRot = Quaternion.Euler(0f, h * turnSpeed * Time.fixedDeltaTime * direction, 0f);
      rb.MoveRotation(rb.rotation * deltaRot);
    }

    // Nitro (pressionar Shift)
    if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
    {
      speed = 2f; // dobro da velocidade
    }
    else
    {
      speed = 1f;
    }

    //Mudar tamanho (pressionar com +/-)
    if (Input.GetKeyDown(KeyCode.N) || Input.GetKeyDown(KeyCode.KeypadPlus))
    {
      transform.localScale += Vector3.one * scaleStep;
    }
    if (Input.GetKeyDown(KeyCode.M) || Input.GetKeyDown(KeyCode.KeypadMinus))
    {
      transform.localScale -= Vector3.one * scaleStep;

      // Impede o carro de ficar invisvel
      if (transform.localScale.x < 0.2f)
        transform.localScale = Vector3.one * 0.2f;
    }

    // Mudar cor (pressionar C)
    if (Input.GetKeyDown(KeyCode.C) && colors.Length > 0)
    {
      colorIndex = (colorIndex + 1) % colors.Length;
      rend.material.color = colors[colorIndex];
    }
  }
}