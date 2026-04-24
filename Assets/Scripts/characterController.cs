using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterController : MonoBehaviour
{
    public float speed = 0.0f;
    private Rigidbody2D r2d;
    private Animator _animator;
    private Vector3 charPos;
    [SerializeField] private GameObject _camera;
    private int sayi;


    void Start()
    {
        r2d = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        charPos = transform.position;
        sayi = 1;
    }

     void FixedUpdate() // 2 defa çalýþýyor
    {
        sayi = 2; 
    } 
    void Update() // per frame 300 kere çalýþýyor.
    {
        
        if (Input.GetKey(KeyCode.Space))
        {
            speed = 1.0f;
            // Debug.Log("Hiz: 1.0f");
        }

        else
        {
            speed = 0.0f;
            // Debug.Log("Hiz: 0.0f");
        }
        _animator.SetFloat("speed", speed);

        charPos = new Vector3(charPos.x + (speed * Time.deltaTime), charPos.y);
        transform.position = charPos; //Hesapladýðým pozisyon karakterime iþlensin.
        
        sayi = 3;
        Debug.Log("Update" + sayi);
    }

    private void LateUpdate()
    {
        sayi = 4;
    }
}
