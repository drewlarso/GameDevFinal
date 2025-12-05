using UnityEngine;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour
{
    public Combatant combatant;
    public Image bgImage;
    public Image fillImage;

    public float lerpSpeed = 5f;

    private Vector3 startPosition = new();

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        transform.position = combatant.showHealthBar ? startPosition : new(0f, -100f, 0f);
        float healthPercent = (float)combatant.health / combatant.maxHealth;
        fillImage.fillAmount = Mathf.Lerp(
            fillImage.fillAmount,
            healthPercent,
            Time.deltaTime * lerpSpeed
        );
    }

    private void LateUpdate()
    {
        transform.LookAt(
            transform.position + Camera.main.transform.rotation * Vector3.forward,
            Camera.main.transform.rotation * Vector3.up
        );
    }
}
