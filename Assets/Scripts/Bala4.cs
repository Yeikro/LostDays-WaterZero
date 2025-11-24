using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bala4 : MonoBehaviour
{
    public float velMovimiento;

    private void Update()
    {
        transform.Translate(Vector3.left * velMovimiento * Time.deltaTime);
        Destroy(gameObject, 2.5f);
    }
}
