using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bala1 : MonoBehaviour
{
    public float velMovimiento;

    private void Update()
    {
        transform.Translate(Vector3.forward * velMovimiento * Time.deltaTime);
        Destroy(gameObject, 2.5f);
    }
}
