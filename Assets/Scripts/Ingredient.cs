using UnityEngine;

public class Ingredient : MonoBehaviour
{
    public string ingredientName = "Мясо";
    public bool isInfinite = false;

    public void SetPhysics(bool isEnabled)
    {
        GetComponent<BoxCollider2D>().enabled = isEnabled;
    }
}