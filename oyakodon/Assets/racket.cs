using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class racket : MonoBehaviour
{
    private Vector3 position;
    private Vector3 screenToWorldPointPosition;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        position = Input.mousePosition;
      position.z = 10f;
      screenToWorldPointPosition = Camera.main.ScreenToWorldPoint(position);
      gameObject.transform.position = screenToWorldPointPosition;
    }
}
