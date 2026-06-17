using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Настройки")]
    public float handleRange = 1f;      // насколько далеко двигается кружок
    public float deadZone = 0f;         // мёртвая зона (игнорировать малые движения)

    [Header("Компоненты")]
    public RectTransform background;    // фон джойстика
    public RectTransform handle;        // кружок

    private Vector2 input = Vector2.zero;
    private Canvas canvas;

    void Start()
    {
        canvas = GetComponentInParent<Canvas>();

        // Ограничиваем движение кружка радиусом фона
        float radius = background.sizeDelta.x / 2f;
        handle.anchorMin = new Vector2(0.5f, 0.5f);
        handle.anchorMax = new Vector2(0.5f, 0.5f);
    }

    // Когда палец коснулся джойстика
    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    // Когда палец двигается
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 position;

        // Переводим позицию пальца в координаты Canvas
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out position
        );

        // Нормализуем: от -1 до 1
        Vector2 clampedPos = position / (background.sizeDelta / 2f);

        // Ограничиваем кружок кругом
        input = Vector2.ClampMagnitude(new Vector2(clampedPos.x, clampedPos.y), handleRange);

        // Применяем мёртвую зону
        if (input.magnitude < deadZone)
            input = Vector2.zero;

        // Двигаем кружок визуально
        handle.anchoredPosition = input * (background.sizeDelta / 2f);
    }

    // Когда палец отпустил
    public void OnPointerUp(PointerEventData eventData)
    {
        input = Vector2.zero;
        handle.anchoredPosition = Vector2.zero; // кружок возвращается в центр
    }

    // Это и есть данные для движения персонажа
    public float Horizontal() => input.x;
    public float Vertical() => input.y;
    public Vector2 Direction() => input;
}