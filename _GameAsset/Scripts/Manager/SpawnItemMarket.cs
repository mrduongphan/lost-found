using UnityEngine;

public class SpawnItemMarket : MonoBehaviour
{
    [SerializeField] GameObject QRCodeReader;
    [SerializeField] Transform QRLocation;
    void Start()
    {
        if (PlayerPrefs.GetInt("QRCodeReader") == 1)
        {
            Instantiate(QRCodeReader, QRLocation.position, QRCodeReader.transform.rotation);
        }
    }

}
