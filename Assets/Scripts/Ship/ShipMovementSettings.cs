using System;
using UnityEngine;

namespace CozyCleaning.Ship
{
    [CreateAssetMenu(menuName = "Custom/Ship movement settings", fileName = "ShipMovementSettings")]
    public class ShipMovementSettings : ScriptableObject
    {
        [Header("Movement")]
        public float MaxMovementSpeed;
        public float Acceleration;
        public float BrakeDecceleration;
        public float Boost;
        public float BoostTime;
        public float MaxTurnSpeed;

        [Header("Tilt")]
        public float MaxForwardRollAngle;
        public float MaxSideRollAngle;
        public float RollSpeed;

        public float MaxRevercedSpeed { get => MaxMovementSpeed / 2; }
    }
}