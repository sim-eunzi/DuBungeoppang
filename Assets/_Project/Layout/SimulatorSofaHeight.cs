using Unity.XR.CoreUtils;
using UnityEngine;
#if UNITY_EDITOR && ENABLE_VR
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
#endif

namespace DuBungeoppang.Layout
{
    // The simulated headset and hands share this parent. Their tracked poses remain free to move.
    [DisallowMultipleComponent]
    public sealed class SimulatorSofaHeight : MonoBehaviour
    {
        [SerializeField] XROrigin xrOrigin;
        [SerializeField] Transform sofaSeat;
        [Tooltip("How far the simulated player sits below standing eye height.")]
        [SerializeField, Min(0f)] float seatedDrop = 0.45f;

#if UNITY_EDITOR && ENABLE_VR
        const float SeatRadius = 0.60f;
        const float StandingRadius = 1.20f;
        float appliedOffset;

        void LateUpdate()
        {
            if (xrOrigin == null || xrOrigin.Camera == null || sofaSeat == null
                || !(InputSystem.GetDevice<XRHMD>() is XRSimulatedHMD))
            {
                SetOffset(0f);
                return;
            }

            Vector3 fromSeat = xrOrigin.Camera.transform.position - sofaSeat.position;
            float distance = Vector3.ProjectOnPlane(fromSeat, Vector3.up).magnitude;
            float standing = Mathf.InverseLerp(SeatRadius, StandingRadius, distance);
            SetOffset(Mathf.SmoothStep(-seatedDrop, 0f, standing));
        }

        void OnDisable() => SetOffset(0f);

        void SetOffset(float offset)
        {
            if (Mathf.Approximately(offset, appliedOffset))
                return;

            transform.position += Vector3.up * (offset - appliedOffset);
            appliedOffset = offset;
        }
#endif
    }
}
