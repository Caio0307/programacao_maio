using UnityEngine;
using UnityEngine.SocialPlatforms;

public class Exercicio_teste : MonoBehaviour
{
    Vector3 velocidadeX = new Vector3(5.0f,0.0f,0.0f);
    Vector3 VelocidadeY = new Vector3(0.0f,5.0f,0.0f);
    void Start()
    {

        transform.position = new Vector2(0.0f,-3.0f);
    
    }

   
    
    
    
    void Update()
    {
       
        if(Input.GetButton("Fire1"))
        {
            transform.localScale = new Vector3(2.0f,2.0f,0.0f);
        }
        else if(Input.GetButtonUp("Fire1"))
        {
            transform.localScale = new Vector3(1.0f,1.0f,0.0f);
        }

        if(Input.GetButton("Horizontal"))
        {
            transform.Translate(5.0f * Time.deltaTime, 0.0f,0.0f);
        }
         

        if(Input.GetButton("Vertical"))
        {
            transform.Translate(0.0f,5.0f * Time.deltaTime,0.0f);
        }



    }
}
