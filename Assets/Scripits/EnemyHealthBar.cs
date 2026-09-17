using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    public HealthSystem enemyHealth;  // HealthSystem from parent
    public Slider slider;
    public Vector3 offset = new Vector3(0, 2.0f, 0); // height above head

    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
        if (enemyHealth == null)
            enemyHealth = GetComponentInParent<HealthSystem>();

        if (enemyHealth != null)
        {
            slider.value = enemyHealth.GetHealthPercent();
            enemyHealth.OnHealthChanged += UpdateBar;
        }
    }

    void LateUpdate()
    {
        if (transform.parent != null)
            transform.position = transform.parent.position + offset;

        if (mainCam)
            transform.rotation = Quaternion.LookRotation(transform.position - mainCam.transform.position);
    }

    void UpdateBar(float normalized)
    {
        slider.value = normalized;
    }

    void OnDestroy()
    {
        if (enemyHealth != null)
            enemyHealth.OnHealthChanged -= UpdateBar;
    }
}
