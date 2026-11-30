using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class Bookbehaviour : MonoBehaviour
{

    [SerializeField] private GameObject uno, dos, tres, cuatro;
    [SerializeField] private int numLibro;

    private void Start()
    {
        numLibro = Random.Range(1, 4);
        switch (numLibro)
        {
            case 1:
                uno.SetActive(true);
                dos.SetActive(false);
                tres.SetActive(false);
                cuatro.SetActive(false);
                break;

            case 2:
                uno.SetActive(false);
                dos.SetActive(true);
                tres.SetActive(false);
                cuatro.SetActive(false);
                break;

            case 3:
                uno.SetActive(false);
                dos.SetActive(false);
                tres.SetActive(true);
                cuatro.SetActive(false);
                break;

            case 4:
                uno.SetActive(false);
                dos.SetActive(false);
                tres.SetActive(false);
                cuatro.SetActive(true);
                break;

            default:

                break;
        }
    }
    

}
