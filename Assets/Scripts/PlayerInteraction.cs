using UnityEngine;
using static System.Collections.Specialized.BitVector32;

public class PlayerInteraction : MonoBehaviour
{
    public Transform carryPoint;
    public float pickupRange = 1f; 

    private Ingredient heldIngredient = null; 

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldIngredient == null)
            {
                TryPickUp();
            }
            else
            {
                DropIngredient();
            }
        }
    }

    void TryPickUp()
    {
        Collider2D[] itemsNearby = Physics2D.OverlapCircleAll(transform.position, pickupRange);

        Ingredient closestIngredient = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D item in itemsNearby)
        {
            Ingredient ingredient = item.GetComponent<Ingredient>();
            if (ingredient != null && ingredient != heldIngredient)
            {
                float distance = Vector2.Distance(transform.position, item.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestIngredient = ingredient;
                }
            }
        }

        if (closestIngredient != null)
        {
            if (closestIngredient.isInfinite)
            {
                GameObject newItem = Instantiate(closestIngredient.gameObject);

                newItem.GetComponent<Ingredient>().isInfinite = false;

                heldIngredient = newItem.GetComponent<Ingredient>();
            }
            else
            {
                heldIngredient = closestIngredient;
            }

            heldIngredient.SetPhysics(false);

            ItemWiggle wiggle = heldIngredient.GetComponent<ItemWiggle>();
            if (wiggle != null) wiggle.enabled = false;

            heldIngredient.transform.SetParent(carryPoint);
            heldIngredient.transform.localPosition = Vector3.zero;
        }
    }

    void DropIngredient()
    {
        if (heldIngredient != null)
        {
            Collider2D[] itemsNearby = Physics2D.OverlapCircleAll(transform.position, pickupRange);
            bool isNearTrash = false;

            foreach (Collider2D item in itemsNearby)
            {
                if (item.GetComponent<TrashCan>() != null)
                {
                    isNearTrash = true;
                    break;
                }
            }

            if (isNearTrash)
            {
                Destroy(heldIngredient.gameObject); 
                heldIngredient = null; 
                return; 
            }

            Station targetStation = null;
            foreach (Collider2D item in itemsNearby)
            {
                Station station = item.GetComponent<Station>();
                if (station != null && !station.hasItem)
                {
                    targetStation = station;
                    break;
                }
            }

            heldIngredient.transform.SetParent(null);

            ItemWiggle wiggle = heldIngredient.GetComponent<ItemWiggle>();
            if (wiggle != null) wiggle.enabled = true;

            if (targetStation != null)
            {
                heldIngredient.transform.position = targetStation.itemPoint.position;
                targetStation.hasItem = true;
                heldIngredient.SetPhysics(true);
            }
            else
            {
                heldIngredient.transform.position = transform.position + new Vector3(0, -0.5f, 0);
                heldIngredient.SetPhysics(true);
            }

            heldIngredient = null;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}