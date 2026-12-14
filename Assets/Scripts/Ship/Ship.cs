using System.Collections;
using UnityEngine;

namespace CozyCleaning.Ship
{
    [RequireComponent(typeof(Rigidbody))]
    public class Ship : MonoBehaviour
    {
        [SerializeField] private Transform _shipModel;

        private Rigidbody _rb;
        private ShipControls _inputs;
        private ShipMovementSettings _settings;

        private Vector2 _moveInput;
        private bool _isBoosting;
        private bool _isboostingUsed;
        private bool _isBraking;

        private float _currentSpeed;
        private float _currentSideRoll;
        private float _currentForwardRoll;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _inputs = new ShipControls();
            _settings = Resources.Load<ShipMovementSettings>("ShipMovementSettings");
        }

        private void OnEnable()
        {
            _inputs.Flight.Enable();
            _isboostingUsed = false;
        }

        private void OnDisable()
        {
            _inputs.Flight.Disable();
        }

        private void Update()
        {
            ReadInput();
            UpdateRoll();
        }

        private void FixedUpdate()
        {
            ApplyMovementAndRotation();
        }

        private void ReadInput()
        {
            _moveInput = _inputs.Flight.Move.ReadValue<Vector2>();
            _isBraking = _inputs.Flight.Brake.IsPressed();

            _isBoosting = _inputs.Flight.Boost.IsPressed();
            if (!_isboostingUsed && _isBoosting)
            {
                StopAllCoroutines();
                _isboostingUsed = true;
            }
            else if (_isboostingUsed && !_isBoosting)
                StartCoroutine(Timer());
        }

        private void ApplyMovementAndRotation()
        {
            float forwardInput = _moveInput.y;
            float turnInput = _moveInput.x;

            float targetSpeed = 0f;
            if (!_isBraking)
            {
                if (forwardInput > 0f)
                {
                    targetSpeed = forwardInput * _settings.MaxMovementSpeed;
                    if (_isboostingUsed)
                        targetSpeed *= _settings.Boost;

                    Debug.Log(_isboostingUsed);
                }
                else if (forwardInput < 0f)
                {
                    targetSpeed = forwardInput * _settings.MaxRevercedSpeed;
                }
            }

            float rate = _isBraking ? _settings.BrakeDecceleration : _settings.Acceleration;
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, targetSpeed, rate * Time.fixedDeltaTime);

            _rb.linearVelocity = transform.forward * _currentSpeed;

            float turnDelta = turnInput * _settings.MaxTurnSpeed * Time.fixedDeltaTime;
            Quaternion deltaRotation = Quaternion.Euler(0f, turnDelta, 0f);
            _rb.MoveRotation(_rb.rotation * deltaRotation);
        }

        private void UpdateRoll()
        {
            if (_shipModel == null)
                return;

            float targetForwardRoll = _moveInput.y * _settings.MaxForwardRollAngle;
            float targetSideRoll = _moveInput.y == 0 ? 0 : (- _moveInput.x * _settings.MaxSideRollAngle);

            _currentForwardRoll = Mathf.Lerp(_currentForwardRoll, targetForwardRoll, Time.deltaTime * _settings.RollSpeed);
            _currentSideRoll = Mathf.Lerp(_currentSideRoll, targetSideRoll, Time.deltaTime * _settings.RollSpeed);

            _shipModel.localRotation = Quaternion.Euler(_currentForwardRoll, 0f, _currentSideRoll);
        }

        private IEnumerator Timer()
        {
            yield return new WaitForSeconds(_settings.BoostTime);
            _isboostingUsed = false;
        }
    }

}