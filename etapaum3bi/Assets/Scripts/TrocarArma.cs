using UnityEngine;

public class TrocarArma : MonoBehaviour
{
   public GameObject arma1;
   public GameObject arma2;
    void Start()
    {
        
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Keypad1))
        {
            arma1.SetActive(true);
            arma2.SetActive(false);
        }
        
        if (Input.GetKeyDown(KeyCode.Keypad2))
        {
            arma1.SetActive(false);
            arma2.SetActive(true);
        }
    }
}
