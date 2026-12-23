
using System.Collections;
using UnityEngine;

public class BreakableBox : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject intactModel;
    [SerializeField] GameObject piecesRoot;
    [SerializeField] GameObject coinPrefab;
    [SerializeField] GameObject heartPrefab;
    [SerializeField] AudioSource boxBreakSFX;

    [Header("Box Type")]
    [SerializeField] bool isPowerUpBox = false;

    [Header("Power Up Drops")]
    [SerializeField] GameObject baseballBatPickup;
    [SerializeField] GameObject boomerangPickup;
    [SerializeField] GameObject boxingGlovesPickup;

    [Header("Break Settings")]
    [SerializeField] float explodeForce = 4f;
    [SerializeField] float explodeRadius = 1.5f;
    [SerializeField] float upForce = 1.5f;
    [SerializeField] float piecesDestroyAfter = 3f;

    [Header("Destruction Dust")]
    [SerializeField] int dustCloudCount = 6;
    [SerializeField] float dustRadius = 0.35f;

    bool broken;

    void Awake()
    {
        if (piecesRoot != null)
            piecesRoot.SetActive(false);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (broken) return;

        var player = collision.collider.GetComponentInParent<PlayerController3D>();
        if (player == null) return;

        if (player.IsGroundPounding())
            Break();
    }

    public void Break()
    {
        if (broken) return;
        broken = true;

        if (intactModel != null) intactModel.SetActive(false);
        if (boxBreakSFX != null) boxBreakSFX.Play();

        if (piecesRoot == null)
        {
            Debug.LogError("PiecesRoot is NULL on BreakableBox. Assign it in the inspector.", this);
            return;
        }

        piecesRoot.SetActive(true);
        piecesRoot.transform.SetParent(null, true);

        if (isPowerUpBox)
        {
            GameObject pickup = null;

            switch (Random.Range(0, 3))
            {
                case 0:
                    pickup = baseballBatPickup;
                    break;

                case 1:
                    pickup = boomerangPickup;
                    break;

                case 2:
                    pickup = boxingGlovesPickup;
                    break;
            }

            if (pickup != null)
            {
                Instantiate(
                    pickup,
                    transform.position,
                    pickup.transform.rotation);
            }
        }
        else
        {
            float dropRoll = Random.value;

            if (dropRoll <= 0.8f)
            {
                if (coinPrefab != null)
                    Instantiate(
                        coinPrefab,
                        transform.position,
                        Quaternion.identity);
            }
            else
            {
                if (heartPrefab != null)
                {
                    Instantiate(
                        heartPrefab,
                        transform.position,
                        heartPrefab.transform.rotation);
                }
            }
        }

        foreach (Transform piece in piecesRoot.transform)
        {
            Rigidbody rb = piece.GetComponent<Rigidbody>();
            if (rb == null) continue;

            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.AddExplosionForce(explodeForce, transform.position, explodeRadius, upForce, ForceMode.Impulse);
        }

        Collider c = GetComponent<Collider>();
        if (c != null) c.enabled = false;

        foreach (var r in GetComponentsInChildren<Renderer>())
            r.enabled = false;

        StartCoroutine(PiecesDieThenCleanup());
    }

    IEnumerator PiecesDieThenCleanup()
    {
        yield return new WaitForSeconds(piecesDestroyAfter);

        if (DustPool.Instance != null)
        {
            DustPool.Instance.SpawnBurst(
                transform.position,
                dustCloudCount,
                dustRadius
            );
        }

        if (piecesRoot != null)
            Destroy(piecesRoot);

        Destroy(gameObject);
    }
}
