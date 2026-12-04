using UnityEngine;

public class MovingSound : MonoBehaviour
{
    public GameObject target;
    public GameObject camera;
    private float timer = 0;
    private Vector3 startPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = camera.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        Vector3 newPosition = new Vector3();
        newPosition.x = Mathf.Cos(timer)*2;
        newPosition.y = Mathf.Sin(timer)*2;
        newPosition.z += Mathf.Cos(timer)*2;
        target.transform.position = startPosition + newPosition;
    }
}
