using UnityEngine;

public class LookAtYWithOffset : MonoBehaviour
{
    public Transform target;      // assign Main Camera / player
    [Tooltip("Tambah yaw (derajat). Positif = putar ke kanan.")]
    public float yawOffset = 0f;  // offset rotasi di sumbu Y dalam derajat

    [Header("Smoothing (optional)")]
    public bool smooth = false;
    [Tooltip("Kecepatan smoothing; semakin besar semakin cepat.")]
    public float smoothSpeed = 8f;

    void LateUpdate()
    {
        if (target == null) return;

        // arah ke target, tapi kunci Y supaya tidak menengok atas/bawah
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.0001f) return;

        // rotasi look at dasar menghadap target (hanya Y)
        Quaternion lookRot = Quaternion.LookRotation(direction, Vector3.up);

        // ambil yaw dan tambahkan offset
        float yaw = lookRot.eulerAngles.y + yawOffset;
        Quaternion finalRot = Quaternion.Euler(0f, yaw, 0f);

        if (smooth)
            transform.rotation = Quaternion.Slerp(transform.rotation, finalRot, Time.deltaTime * smoothSpeed);
        else
            transform.rotation = finalRot;
    }
}
