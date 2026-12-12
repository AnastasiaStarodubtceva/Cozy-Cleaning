using UnityEngine;

namespace CozyCleaning.Ship
{
    [RequireComponent(typeof(Rigidbody))]
    public class Ship : MonoBehaviour
    {


        private Transform _transform;
        private Rigidbody _rb;
        private ShipControls _inputs;
        private ShipMovementSettngs _settings;
    }

}