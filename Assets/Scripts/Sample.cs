using System.Collections;
using UnityEngine;


public class Sample : MonoBehaviour
{
    Vector3 vec;
    public GameObject candy;
    void Start()
    {
        StartCoroutine(Method());
    }

    void Update()
    {
        
    }
    IEnumerator Method()
    {
        int n = 1;
        Debug.Log("hi");
        yield return new WaitForSeconds(2f);
        Debug.Log("Coro");
        yield return null;
        while (n < 100)
        {
            Debug.Log(++n);
            yield return new WaitForSeconds(1f);
        }
    }

    IEnumerator CandyMove()
    {
        yield return new WaitForSeconds(2f);
        vec.x = 1;
        yield return new WaitForSeconds(2f);
        vec.x = 0;
        vec.y = 1;
        yield return new WaitForSeconds(2f);
        vec.y = 0;
        vec.z = 1;
    }
}
