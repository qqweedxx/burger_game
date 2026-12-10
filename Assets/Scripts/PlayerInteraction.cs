using UnityEngine;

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
        PlateStack closestStack = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D item in itemsNearby)
        {
            // Ищем ингредиенты (включая тарелки на столе)
            Ingredient ingredient = item.GetComponent<Ingredient>();
            if (ingredient != null && ingredient != heldIngredient)
            {
                float distance = Vector2.Distance(transform.position, item.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestIngredient = ingredient;
                    closestStack = null;
                }
            }

            // Ищем стопку тарелок
            PlateStack stack = item.GetComponent<PlateStack>();
            if (stack != null && heldIngredient == null)
            {
                float distance = Vector2.Distance(transform.position, item.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestStack = stack;
                    closestIngredient = null;
                }
            }
        }

        // Если нашли стопку — просим ее поставить тарелку на стол!
        if (closestStack != null)
        {
            closestStack.TrySpawnPlate();
            return;
        }

        // Если нашли ингредиент или тарелку на столе — берем в руки
        if (closestIngredient != null)
        {
            // Если это тарелка со стола — освобождаем стол
            Plate plateScript = closestIngredient.GetComponent<Plate>();
            if (plateScript != null && plateScript.mySpot != null)
            {
                plateScript.mySpot.hasPlate = false;
            }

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

            TrashCan targetTrash = null;
            Station targetStation = null;

            foreach (Collider2D item in itemsNearby)
            {
                TrashCan trash = item.GetComponent<TrashCan>();
                if (trash != null && targetTrash == null) targetTrash = trash;

                Station station = item.GetComponent<Station>();
                if (station != null && !station.hasItem && targetStation == null) targetStation = station;
            }

            // Выкидываем в мусорку
            if (targetTrash != null && targetTrash.isOpen)
            {
                Destroy(heldIngredient.gameObject);
                heldIngredient = null;
                targetTrash.CloseLid();
                return;
            }

            // Кладем на стол или на пол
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