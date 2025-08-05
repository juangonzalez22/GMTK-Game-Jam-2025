
using UnityEngine;

public class BackrgounParallax : MonoBehaviour
{
    public float Duration;
    public float xMovement;
    public float yMovement;

    private Vector3 initialPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialPosition = transform.position;
        moveX();
        moveY();
    }


    public void moveY()
    {
        LeanTween.moveLocalY(gameObject, initialPosition.y + yMovement, Duration)
                 .setOnComplete(() => {
                     transform.position = initialPosition;
                     moveY();
                 });    


    }
    public void moveX()
    {
        LeanTween.moveLocalX(gameObject, initialPosition.x + xMovement, Duration)
                 .setOnComplete(() => {
                     transform.position = initialPosition;
                     moveX(); 
                 });
    }
}
