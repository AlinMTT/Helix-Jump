using UnityEngine;

public class GameConltroller : MonoBehaviour
{
   public Transform player;
    public Transform column;
    public GameObject platformPrefab;
    public GameObject badPlatformPrefab;
     private int badChance = 25;
    private GameObject platform;
    private float offset = 0.35f;

    void randomPlatform()
    {
        if (Random.Range(0, 100) < badChance)
        {
            platform = badPlatformPrefab;
        }
        else
        {
            platform = platformPrefab;
        }
    }
    void Start()
    {
        Cursor.visible = false;
        
        for (int i = -3; i < 5; i++)
        {
            int platformCount = 0;
            if (Random.Range(0, 2) == 1)
            {
                randomPlatform();
                Instantiate(platform,
                        column.transform.position + new Vector3(-offset, i * 2f, offset),
                        Quaternion.Euler(-90, 0, 0),
                        column.transform);
                platformCount++;
            }
            if (Random.Range(0, 2) == 1)
            {
                randomPlatform();
                Instantiate(platform,
                        column.transform.position + new Vector3(offset, i * 2f, offset),
                        Quaternion.Euler(-90, 90, 0),
                        column.transform);
                platformCount++;
            }
            if (Random.Range(0, 2) == 1)
            {
                randomPlatform();
                Instantiate(platform,
                        column.transform.position + new Vector3(-offset, i * 2f, -offset),
                        Quaternion.Euler(-90, -90, 0),
                        column.transform);
                platformCount++;
            }
            if (platformCount < 3)
            {
                if (Random.Range(0, 2) == 1)
                {
                    randomPlatform();
                    Instantiate(platform,
                            column.transform.position + new Vector3(offset, i * 2f, -offset),
                            Quaternion.Euler(-90, 180, 0),
                            column.transform);
                }
            }
        }
        badChance++;
    }

}
