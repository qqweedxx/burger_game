using UnityEngine;

public class PlateStack : MonoBehaviour
{
    public GameObject platePrefab; 
    public PlateSpot targetPlateSpot; 
    public GameObject promptText; 

    void Start()
    {
        if (promptText != null) promptText.SetActive(false);
    }

    public void TrySpawnPlate()
    {
        if (targetPlateSpot != null && !targetPlateSpot.hasPlate)
        {
            GameObject newPlate = Instantiate(platePrefab, targetPlateSpot.spawnPoint.position, Quaternion.identity);

            newPlate.GetComponent<Plate>().mySpot = targetPlateSpot;

            targetPlateSpot.hasPlate = true;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && promptText != null) promptText.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && promptText != null) promptText.SetActive(false);
    }
}