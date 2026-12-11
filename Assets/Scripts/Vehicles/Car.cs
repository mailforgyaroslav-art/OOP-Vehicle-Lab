
using UnityEngine;

// INHERITANCE: Car наследуетс€ от Vehicle.
public class Car : Vehicle
{
    // —корость поворота автомобил€.
    [SerializeField] private float turnSpeed = 30f;

    // POLYMORPHISM: измен€ем поведение Move().
    public override void Move()
    {
        // »спользуем движение родительского класса.
        base.Move();

        // ƒобавл€ем поворот вокруг оси Y.
        transform.Rotate(Vector3.up * turnSpeed * Time.deltaTime);
    }

}
