using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// 놓은 자리에 1초 떠 있다가 home으로 돌아간다(설계서 p10). 주전자·주걱·붕어빵에 쓴다.
// 붕어빵의 home은 틀이 쟁반 칸에 놓을 때 정한다.
[RequireComponent(typeof(XRGrabInteractable))]
public class ReturnHome : MonoBehaviour
{
    public Transform home;
    public float delay = 1f;
    [SerializeField, Tooltip("플레이 시작 시 이 도구의 위치와 회전을 복귀 지점에 기록합니다.")]
    bool useInitialPlacement;

    float releasedAt = -1f;

    void Awake()
    {
        if (useInitialPlacement && home != null)
            home.SetPositionAndRotation(transform.position, transform.rotation);

        var grab = GetComponent<XRGrabInteractable>();
        grab.selectEntered.AddListener(_ => releasedAt = -1f);
        grab.selectExited.AddListener(_ => releasedAt = Time.time);
    }

    void Update()
    {
        if (home == null || releasedAt < 0f || Time.time - releasedAt < delay) return;
        transform.SetPositionAndRotation(home.position, home.rotation);
        releasedAt = -1f;
    }
}
