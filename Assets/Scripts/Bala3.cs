using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bala3 : MonoBehaviour
{
    public float velMovimiento;

    private void Update()
    {
        transform.Translate(Vector3.right * velMovimiento * Time.deltaTime);
        Destroy(gameObject, 2.5f);
    }
}
