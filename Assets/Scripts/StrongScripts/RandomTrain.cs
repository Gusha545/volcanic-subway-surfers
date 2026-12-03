using UnityEngine;

public class RandomTrain : MonoBehaviour
{
    public int random;

    private void Start()
    {
        random = 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("RandomTrain"))
        {
            random = 1;
        }
    }

}