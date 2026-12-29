using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorTile : MonoBehaviour
{
    public int x, z;
    public bool isAvailable = true;
    public bool isRepairTile = false;

    private Renderer rend;
    private Rigidbody rb;
    private Vector3 originalPos;
    private Vector3 originalScale;
    private Material matIdle, matWarning, matRepair;

    public void Init(int gx, int gz, Material idle, Material warn, Material repair)
    {
        x = gx; z = gz;
        matIdle = idle; matWarning = warn; matRepair = repair;
        rend = GetComponent<Renderer>();
        rb = GetComponent<Rigidbody>();
        originalPos = transform.localPosition;
        originalScale = transform.localScale;
        RespawnTile(false);
    }

    public void TriggerCrumble(float delay)
    {
        if (!isAvailable) return;
        isAvailable = false;

        if (isRepairTile && GridManager.Instance != null)
        {
            EventsManager.RaiseRepairTriggered();
            GridManager.Instance.RepairRandomTiles(3);
        }

        StartCoroutine(CrumbleRoutine(delay));
    }

    private IEnumerator CrumbleRoutine(float delay)
    {
        rend.material = matWarning;
        float elapsed = 0f;

        while (elapsed < delay)
        {
            elapsed += Time.deltaTime;
            float shake = Mathf.Sin(elapsed * 55f) * 0.04f;
            transform.localPosition = originalPos + new Vector3(shake, 0, shake);
            yield return null;
        }

        EventsManager.RaiseTileCrumble();

        transform.localPosition = originalPos;
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.AddTorque(Random.insideUnitSphere * 8f, ForceMode.Impulse);

        float fallTime = 0f;
        while (fallTime < 0.7f)
        {
            fallTime += Time.deltaTime;
            transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, fallTime / 0.7f);
            yield return null;
        }

        gameObject.SetActive(false);
    }

    public void RespawnTile(bool allowRepair = true)
    {
        StopAllCoroutines();
        gameObject.SetActive(true);
        isAvailable = true;

        float chance = DifficultyManager.Instance != null ? DifficultyManager.Instance.GetConfig().repairTileChance : 0.14f;
        isRepairTile = allowRepair && (Random.value < chance);

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.localPosition = originalPos;
        transform.localRotation = Quaternion.identity;
        transform.localScale = originalScale;
        rend.material = isRepairTile ? matRepair : matIdle;
    }
}
