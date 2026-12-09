using UnityEngine;

public class ItemWiggle : MonoBehaviour
{
    public float speed = 5f;          // Как быстро пульсирует
    public float amount = 0.1f;       // Насколько сильно увеличивается (0.1 = на 10%)

    private Vector3 originalScale;    // Запоминаем изначальный размер
    private bool isPlayerNear = false;

    void Start()
    {
        // Запоминаем, какого размера предмет был в самом начале
        originalScale = transform.localScale;
    }

    void Update()
    {
        // Если игрок рядом — начинаем пульсировать
        if (isPlayerNear)
        {
            // Mathf.Sin создает плавную волну от -1 до 1
            float wave = Mathf.Sin(Time.time * speed) * amount;

            // Добавляем эту волну к изначальному размеру
            transform.localScale = originalScale + new Vector3(wave, wave, 0);
        }
        else
        {
            // Если отошел — возвращаем обычный размер
            transform.localScale = originalScale;
        }
    }

    // Когда игрок заходит в триггер
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
        }
    }

    // Когда игрок выходит
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
        }
    }
}