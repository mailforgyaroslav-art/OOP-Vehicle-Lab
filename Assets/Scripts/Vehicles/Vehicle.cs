
using UnityEngine;

public class Vehicle : MonoBehaviour
{
    // ENCAPSULATION: скрываем данные внутри класса.
    [SerializeField] private float speed = 5f;

    // Свойство для безопасного доступа к скорости.
    public float Speed
    {
        // Возвращаем текущую скорость.
        get
        {
            return speed;
        }

        // Проверяем значение перед сохранением.
        set
        {
            speed = Mathf.Clamp(value, 0f, 50f);
        }
    }

    // Проверяем значения, введённые в Inspector.
    private void OnValidate()
    {
        Speed = speed;
    }

    // Общий метод движения транспорта.
    public virtual void Move()
    {
        transform.Translate(
            Vector3.forward * Speed * Time.deltaTime
        );
    }
    protected virtual void Update()
    {
        Move();
    }
}
