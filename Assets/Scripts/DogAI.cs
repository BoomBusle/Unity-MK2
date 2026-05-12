using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DogAI : MonoBehaviour
{
    public float speed = 3.8f;
    public float catchDistance = 1.1f;
    public float sensorRange = 2.5f;
    public float sensorRadius = 0.45f;
    public Transform target;

    static readonly float[] ProbeAngles = { 0f, 25f, -25f, 50f, -50f, 80f, -80f, 120f, -120f };

    Rigidbody rb;
    Vector3 currentDir;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        rb.useGravity = false;
        currentDir = transform.forward;
    }

    void Start()
    {
        if (target == null)
        {
            var fox = Object.FindFirstObjectByType<FoxController>();
            if (fox != null) target = fox.transform;
        }
    }

    void FixedUpdate()
    {
        if (target == null) return;

        Vector3 toFox = target.position - transform.position;
        toFox.y = 0f;
        float dist = toFox.magnitude;

        if (dist < catchDistance)
        {
            if (GameManager.Instance != null) GameManager.Instance.Lose();
            rb.linearVelocity = Vector3.zero;
            return;
        }

        Vector3 desired = toFox.normalized;
        Vector3 chosen = ChooseDirection(desired, dist);

        currentDir = Vector3.Slerp(currentDir, chosen, 0.35f).normalized;
        rb.linearVelocity = new Vector3(currentDir.x * speed, 0f, currentDir.z * speed);
        transform.forward = currentDir;
    }

    Vector3 ChooseDirection(Vector3 desired, float distToFox)
    {
        Vector3 origin = transform.position + Vector3.up * 0.3f;
        Vector3 best = desired;
        float bestScore = float.NegativeInfinity;
        float probeLen = Mathf.Min(sensorRange, distToFox);

        foreach (var a in ProbeAngles)
        {
            Vector3 dir = Quaternion.AngleAxis(a, Vector3.up) * desired;

            bool blocked = false;
            float clearDist = probeLen;
            if (Physics.SphereCast(origin, sensorRadius, dir, out RaycastHit hit, probeLen))
            {
                if (hit.collider.GetComponent<FoxController>() == null &&
                    hit.collider.transform != transform &&
                    !hit.collider.transform.IsChildOf(transform))
                {
                    blocked = true;
                    clearDist = hit.distance;
                }
            }

            float alignment = Vector3.Dot(dir, desired);
            float score = alignment * 1.0f + (clearDist / probeLen) * 1.5f;
            if (blocked) score -= 1.5f;

            if (score > bestScore)
            {
                bestScore = score;
                best = dir;
            }
        }

        return best;
    }
}
