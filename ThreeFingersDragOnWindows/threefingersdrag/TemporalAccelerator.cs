using ThreeFingersDragOnWindows.utils;

namespace ThreeFingersDragOnWindows.threefingersdrag;

// Temporal acceleration: multiplier grows while movement continues without stopping; resets when you stop.
// Distinct from DistanceManager.ApplySpeedAndAcc (instantaneous mouseVelocity scaling).
public class TemporalAccelerator {

    // Tuning
    public const float RAMP_MS = 250f;   // time to reach full extra
    public const float MAX_EXTRA = 2.0f; // extra multiplier at full ramp (1x + MAX_EXTRA)

    private float _moveMs;

    public float MoveMs => _moveMs;

    // Call on every MOVING event with elapsed ms since previous event.
    public void Update(float elapsedMs){
        if(elapsedMs > 0) _moveMs += elapsedMs;
    }

    public void Reset(){
        _moveMs = 0;
    }

    // boost = accel * min(moveMs/RAMP_MS, MAX_EXTRA); accel<=0 disables.
    public float CurrentBoost(float acceleration){
        if(acceleration <= 0) return 1f;
        float extra = acceleration * System.Math.Min(_moveMs / RAMP_MS, MAX_EXTRA);
        return 1f + extra;
    }

    public Point Apply(Point delta, float acceleration){
        float boost = CurrentBoost(acceleration);
        delta.Multiply(boost);
        return delta;
    }

}