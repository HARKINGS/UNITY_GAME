using UnityEngine;

public class LifeTimeDestroy : MonoBehaviour
{
    [SerializeField] private float TIME = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(this.gameObject, TIME);
    }
}
