using UnityEngine;

public class PotMovement : MonoBehaviour
{
    public float moveSpeed = 10f;
    public ParticleSystem collectEffect;
    public ParticleSystem blueExplosionEffect;
    public ParticleSystem greenExplosionEffect;
    private Vector3[] positions;
    private int currentIndex = 0;
    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
        CalculatePositions();
        transform.position = positions[currentIndex];
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;
        MoveToTarget();
    }

    public void HandleInput()
    {
        currentIndex = (currentIndex + 1) % positions.Length;
    }



    void MoveToTarget()
    {
        transform.position = Vector3.Lerp(
            transform.position,
            positions[currentIndex],
            moveSpeed * Time.deltaTime
        );
    }

    void CalculatePositions()
    {
        positions = new Vector3[3];

        float yViewport = 0.1f;

        positions[0] = ViewportToWorld(0.2f, yViewport);
        positions[1] = ViewportToWorld(0.5f, yViewport);
        positions[2] = ViewportToWorld(0.8f, yViewport);
    }

    Vector3 ViewportToWorld(float x, float y)
    {
        Vector3 viewportPos = new Vector3(x, y, 0);
        Vector3 worldPos = mainCam.ViewportToWorldPoint(viewportPos);
        worldPos.z = 0;
        return worldPos;
    }

    public void ResetPot()
    {
        currentIndex = 0;
        transform.position = positions[currentIndex];
    }

}
