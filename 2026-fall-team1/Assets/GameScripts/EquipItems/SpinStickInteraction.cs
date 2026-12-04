using UnityEngine;
using UnityEngine.InputSystem;
using UnityEditor;

#if UNITY_EDITOR
[InitializeOnLoad]
#endif
public class SpinStickInteraction : IInputInteraction<Vector2>
{
    public float minMagnitude = 0.7f; // How far the stick must be pushed out
    public float requiredAngle = 360f; // Full circle in degrees
    public float maxTime = 1.5f; // Reset if the player spins too slowly

    private float _accumulatedAngle;
    private float _lastAngle;
    private float _startTime;
    private bool _isTracking;

    static SpinStickInteraction()
    {
        InputSystem.RegisterInteraction<SpinStickInteraction>();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize() { }

    public void Process(ref InputInteractionContext context)
    {
        Vector2 stick = context.ReadValue<Vector2>();

        // Reset if the stick returns toward the center
        if (stick.magnitude < minMagnitude)
        {
            if (_isTracking)
            {
                _isTracking = false;
                context.Canceled();
            }
            return;
        }

        // Convert the Vector2 position into an angle (-180 to 180)
        float currentAngle = Mathf.Atan2(stick.y, stick.x) * Mathf.Rad2Deg;

        if (!_isTracking)
        {
            _isTracking = true;
            _lastAngle = currentAngle;
            _accumulatedAngle = 0f;
            _startTime = Time.time;
            context.Started();
            return;
        }

        // Reset if the spin takes too long
        if (Time.time - _startTime > maxTime)
        {
            _isTracking = false;
            context.Canceled();
            return;
        }

        // DeltaAngle safely handles the wrap-around from 180 to -180 degrees
        float delta = Mathf.DeltaAngle(_lastAngle, currentAngle);

        // Reset if the player reverses spin direction
        if (_accumulatedAngle != 0f && Mathf.Sign(delta) != Mathf.Sign(_accumulatedAngle))
        {
            _accumulatedAngle = 0f;
            _startTime = Time.time;
        }

        _accumulatedAngle += delta;
        _lastAngle = currentAngle;

        // Trigger Performed once a full circle is reached
        if (Mathf.Abs(_accumulatedAngle) >= requiredAngle)
        {
            context.Performed();
            _accumulatedAngle = 0f; // Reset for continuous spinning
            _startTime = Time.time;
        }
    }

    public void Reset()
    {
        _isTracking = false;
        _accumulatedAngle = 0f;
    }
}