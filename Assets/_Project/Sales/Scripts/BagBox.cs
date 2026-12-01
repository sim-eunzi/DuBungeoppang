using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// 손님 봉투(Spot_Bag_L/R)의 20×20×20cm 트리거. 손으로 잡고 넣은 붕어빵만 담는다(설계서 p15).
// 쟁반 위에 놓인 것·꺼내는 중이 아닌 것은 isSelected가 아니라 안 담긴다.
// 덤 없음: 주문 수까지만 담고, 손님이 없거나 주문이 차면 상자를 끈다.
[RequireComponent(typeof(BoxCollider))]
public class BagBox : MonoBehaviour
{
    public Customer customer;
    public AudioClip rustle;
    public float hapticAmplitude = 0.3f; // 담은 손 약(p29)
    public float hapticSeconds = 0.1f;

    public int Count { get; private set; }
    public int PerfectCount { get; private set; }
    public int RawCount { get; private set; }
    public bool IsOpen => Selling && customer.IsPresent && !customer.IsLeaving && Count < customer.Order;
    // 장사가 끝나면(Result) 덜 찬 봉투는 그대로 0원
    static bool Selling => Shop.Phase == ShopPhase.Business || Shop.Phase == ShopPhase.Tutorial;

    BoxCollider box;
    AudioSource sound;

    void Awake()
    {
        box = GetComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = Vector3.one * 0.2f;
        sound = gameObject.AddComponent<AudioSource>();
        sound.playOnAwake = false;
        sound.spatialBlend = 1f;
    }

    // 새 손님이 오거나 떠나면 봉투를 비운다(시간 끝이면 담은 붕어빵은 버려진다)
    public void Clear()
    {
        Count = 0;
        PerfectCount = 0;
        RawCount = 0;
    }

    void Update()
    {
        box.enabled = IsOpen;
    }

    // 같은 물리 단계에 두 마리가 들어와도 하나씩 세므로 여기서도 다시 확인한다
    void OnTriggerStay(Collider other)
    {
        if (!IsOpen) return;
        if (!other.CompareTag("Fish")) return;
        var grab = other.GetComponentInParent<XRGrabInteractable>();
        if (grab == null || !grab.isSelected) return;
        var fish = grab.GetComponent<Fish>();
        if (fish == null) return;

        Count++;
        if (fish.state == BakeState.Perfect) PerfectCount++;
        else if (fish.state == BakeState.Raw) RawCount++;
        customer.bubble.SetBagCount(Count);
        sound.PlayOneShot(rustle);
        if (grab.firstInteractorSelecting is XRBaseInputInteractor hand) hand.SendHapticImpulse(hapticAmplitude, hapticSeconds);

        grab.interactionManager.CancelInteractableSelection((IXRSelectInteractable)grab);
        Destroy(grab.gameObject);
    }
}
