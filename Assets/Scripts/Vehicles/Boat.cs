
using UnityEngine;

// INHERITANCE: Boat наследуется от Vehicle.
public class Boat : Vehicle
{
    // Амплитуда покачивания в градусах.
    [SerializeField] private float rockingAngle = 10f;

    // Скорость покачивания.
    [SerializeField] private float rockingSpeed = 2f;

    // POLYMORPHISM: изменяем движение для лодки.
    public override void Move()
    {
        // Используем движение вперёд из Vehicle.
        base.Move();

        // Рассчитываем угол покачивания.
        float angle = Mathf.Sin(Time.time * rockingSpeed)
                      * rockingAngle;

        // Устанавливаем наклон вокруг оси Z.
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

}
