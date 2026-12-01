using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// 반죽 주전자. 주둥이 끝(spout, 앞 방향 = 붓는 방향)이 아래에서 45° 안이면 붓는 중(설계서 p9).
// 반죽이 찼는지는 MoldStation이 거리와 IsTilted로 정한다.
[RequireComponent(typeof(XRGrabInteractable))]
public class Kettle : MonoBehaviour
{
    public Transform spout;
    public float pourAngle = 45f;
    public Transform stream;        // 반죽 줄기. 붓는 동안 주둥이에서 아래로
    public float streamLength = 0.12f;
    public AudioSource pourLoop;    // loop_batter_pour

    public XRGrabInteractable Grab { get; private set; }
    public bool IsTilted => Vector3.Angle(spout.forward, Vector3.down) <= pourAngle;

    void Awake()
    {
        Grab = GetComponent<XRGrabInteractable>();
    }

    void Update()
    {
        bool pouring = IsTilted;
        stream.gameObject.SetActive(pouring);
        if (pouring)
        {
            stream.SetPositionAndRotation(spout.position + Vector3.down * streamLength * 0.5f, Quaternion.identity);
        }
        if (pourLoop == null) return;
        if (pouring && !pourLoop.isPlaying) pourLoop.Play();
        else if (!pouring && pourLoop.isPlaying) pourLoop.Stop();
    }
}
