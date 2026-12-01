using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class HologramDecoy : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject hologram;
    [SerializeField] private TMP_Text hologramText;

    [Header("Ability Settings")]
    [SerializeField] private float duration = 5f;
    [SerializeField] private float cooldown = 15f;

    private float activeUntil;
    private float cooldownUntil;

    private Vector3 decoyPosition;

    public bool IsActive => Time.time < activeUntil;

    public Vector3 DecoyPosition => decoyPosition;

    private void Awake()
    {
        hologram.SetActive(false);
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (Input.GetKeyDown(KeyCode.Q) && Time.time >= cooldownUntil)
        {
            DeployHologram();
        }

        if (hologram.activeSelf && !IsActive)
        {
            hologram.SetActive(false);
        }

        UpdateUI();
    }

    private void DeployHologram()
    {
        if (!NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 1.5f, NavMesh.AllAreas))
        {
            return;
        }

        decoyPosition = hit.position;

        hologram.transform.position = decoyPosition + Vector3.up;

        hologram.transform.rotation = transform.rotation;

        hologram.SetActive(true);

        activeUntil = Time.time + duration;
        cooldownUntil = Time.time + cooldown;
    }

    private void UpdateUI()
    {
        if (IsActive)
        {
            float remaining = activeUntil - Time.time;

            hologramText.text = $"[Q] Hologram: ACTIVE ({remaining:F1}s)";

            hologramText.color = Color.cyan;
        }
        else if (Time.time < cooldownUntil)
        {
            float remaining = cooldownUntil - Time.time;

            hologramText.text = $"[Q] Recharging: {remaining:F1}s";

            hologramText.color = Color.yellow;
        }
        else
        {
            hologramText.text = "[Q] Hologram: READY";

            hologramText.color = Color.green;
        }
    }
}