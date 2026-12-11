
using UnityEngine;

// INHERITANCE: Plane наследуется от Vehicle.
public class Plane : Vehicle
{
    // Скорость набора высоты.
    [SerializeField] private float climbSpeed = 2f;

    // POLYMORPHISM: собственная реализация движения.
    public override void Move()
    {
        // Движемся вперёд с помощью родительского класса.  
        base.Move();

        // Дополнительно поднимаемся по мировой оси Y.
        transform.Translate(
            Vector3.up * climbSpeed * Time.deltaTime,
            Space.World
        );
    }
}
