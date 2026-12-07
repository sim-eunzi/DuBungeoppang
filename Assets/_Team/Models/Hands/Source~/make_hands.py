"""두 손 모델 (흰 목장갑 위에 투명 비닐장갑, 붕어빵 노점 실물 기준)(펴진 손, 쥔 손) x (왼손, 오른손) GLB 4개를 만든다.

좌표는 Unity 기준으로 오른손을 짓는다: +Z 앞(손가락 방향), +Y 위(엄지 쪽), 손바닥은 -X.
glTFast는 가져올 때 X를 뒤집으므로, 오른손 GLB = Unity 좌표를 X로 뒤집어 저장,
왼손 GLB = Unity 오른손 좌표 그대로 저장 (Unity에서 보면 거울상 = 왼손).
원점은 쥔 손의 손잡이 구멍 가운데 = 컨트롤러 그립 위치.
"""
import sys
import numpy as np
import trimesh
from trimesh.visual.material import PBRMaterial

COTTON = [236, 232, 220, 255]  # 목장갑: 회색 도는 미색 면
CUFF = [214, 208, 194, 255]    # 목장갑 손목 시보리 (조금 어둡게)
HEM = [242, 194, 48, 255]      # 목장갑 손목 끝 노란 테두리 실
VINYL = [255, 255, 255, 70]    # 위생 비닐장갑: 투명, 반짝임
SHIFT = np.array([0.024, 0.0, -0.025])  # 쥔 손 구멍을 원점으로


def capsule(a, b, r):
    a, b = np.asarray(a, float), np.asarray(b, float)
    d = b - a
    L = np.linalg.norm(d)
    m = trimesh.creation.capsule(height=L, radius=r, count=[12, 12])
    m.apply_translation(-m.bounds.mean(axis=0))  # 가운데로
    m.apply_transform(trimesh.geometry.align_vectors([0, 0, 1], d / L))
    m.apply_translation((a + b) / 2)
    return m


def rounded_box(lo, hi, r):
    pts = []
    s = trimesh.creation.icosphere(subdivisions=1, radius=r).vertices
    for x in (lo[0] + r, hi[0] - r):
        for y in (lo[1] + r, hi[1] - r):
            for z in (lo[2] + r, hi[2] - r):
                pts.append(s + [x, y, z])
    return trimesh.convex.convex_hull(np.vstack(pts))


def rot_dir(a):
    """+Z를 손바닥(-X) 쪽으로 a도 굽힌 방향."""
    a = np.radians(a)
    return np.array([-np.sin(a), 0.0, np.cos(a)])


POSES = {
    #        손가락 (첫마디, 둘째마디) 굽힘, 엄지 두 마디 방향
    "Open": dict(curl=(30, 25), thumb=[(-0.35, 0.5, 0.8), (-0.35, 0.3, 0.9)]),
    "Grab": dict(curl=(80, 88), thumb=[(-0.25, 0.28, 0.93), (-0.85, -0.35, 0.4)]),
}
FINGERS = [  # y 위치, 길이 배율 (검지가 위)
    (0.030, 1.00), (0.010, 1.08), (-0.010, 1.00), (-0.029, 0.85)]


def hand_shell(p, grow=0.0, tip=0.0):
    """손 모양 캡슐 묶음. grow만큼 두껍게, 손가락 끝은 tip만큼 길게 (비닐장갑 겉껍질용)."""
    parts = [rounded_box([-0.021 - grow, -0.043 - grow, -0.047], [0.021 + grow, 0.043 + grow, 0.041 + grow], 0.014 + grow)]
    for y, k in FINGERS:
        base = np.array([-0.003, y, 0.032])
        j1 = base + 0.034 * k * rot_dir(p["curl"][0])
        d2 = rot_dir(sum(p["curl"]))
        tipp = j1 + (0.028 * k + tip) * d2
        parts += [capsule(base, j1, 0.0125 + grow), capsule(j1, tipp, 0.012 + grow)]
    tb = np.array([-0.012, 0.036, -0.012])
    d1, d2 = (np.array(v) / np.linalg.norm(v) for v in p["thumb"])
    tj = tb + 0.032 * d1
    parts += [capsule(tb, tj, 0.0145 + grow), capsule(tj, tj + (0.026 + tip) * d2, 0.0135 + grow)]
    return parts


def open_tube(z0, z1, r0, r1, n=20):
    """뚜껑 없는 원뿔대 (비닐장갑 손목). 양면 머티리얼로 보인다."""
    a = np.linspace(0, 2 * np.pi, n, endpoint=False)
    ring = lambda z, r: np.c_[r * np.cos(a), r * np.sin(a), np.full(n, z)]
    v = np.vstack([ring(z0, r0), ring(z1, r1)])
    i = np.arange(n); j = (i + 1) % n
    f = np.vstack([np.c_[i, j, i + n], np.c_[j, j + n, i + n]])
    return trimesh.Trimesh(v, f, process=False)


def build_right(pose):
    """목장갑 + 그 위 비닐장갑. 이름 -> 메시."""
    p = POSES[pose]
    # 캡슐을 하나로 합쳐야 투명 비닐 안쪽에 이음매가 겹쳐 보이지 않는다
    cotton = trimesh.boolean.union(hand_shell(p) + [capsule([0, 0, -0.04], [0, 0, -0.05], 0.029)])
    cuff = trimesh.creation.cylinder(radius=0.031, height=0.03, sections=20)  # 목장갑 시보리
    cuff.apply_translation([0, 0, -0.064])
    vinyl = trimesh.util.concatenate([trimesh.boolean.union(hand_shell(p, grow=0.0035, tip=0.007)),
                                      open_tube(-0.035, -0.088, 0.031, 0.041)])
    # 소매는 뺐다: 카메라 가까이에서 화면 아래를 가렸다 (인게임 확인 12/7)
    hem = trimesh.creation.annulus(r_min=0.025, r_max=0.0322, height=0.006, sections=20)  # 손목 끝 노란 테두리 (가운데는 뚫림)
    hem.apply_translation([0, 0, -0.0765])
    parts = {"Cotton": cotton, "Cuff": cuff, "Hem": hem, "Vinyl": vinyl}
    for m in parts.values():
        m.apply_translation(SHIFT)
    return parts


def srgb_to_linear(c):
    """glTF baseColorFactor는 linear 값이라 sRGB 색을 바꿔 넣는다. 알파는 그대로."""
    x = np.array(c[:3]) / 255
    lin = np.where(x <= 0.04045, x / 12.92, ((x + 0.055) / 1.055) ** 2.4)
    return [*lin, c[3] / 255]


MATS = {  # 색(sRGB, 알파), 거칠기, 투명
    "Cotton": (COTTON, 0.95, False),
    "Cuff": (CUFF, 0.95, False),
    "Hem": (HEM, 0.9, False),
    "Vinyl": (VINYL, 0.12, True),
}


def export(parts, path, mirror_x):
    scene = trimesh.Scene()
    for name, m in parts.items():
        c, rough, clear = MATS[name]
        m = m.copy()
        if mirror_x:
            m.apply_transform(np.diag([-1, 1, 1, 1]))
        m.visual = trimesh.visual.TextureVisuals(material=PBRMaterial(
            name=f"Glove_{name}", baseColorFactor=srgb_to_linear(c), metallicFactor=0.0,
            roughnessFactor=rough, alphaMode="BLEND" if clear else "OPAQUE", doubleSided=clear))
        scene.add_geometry(m, node_name=name, geom_name=name)
    scene.export(path)


if __name__ == "__main__":
    out = sys.argv[1]
    for pose in POSES:
        parts = build_right(pose)
        assert all(m.area > 0 for m in parts.values())
        bare = {k: m for k, m in parts.items() if k != "Vinyl"}  # 비닐 없는 버전 (목장갑만)
        for suffix, ps in (("", parts), ("_NoVinyl", bare)):
            export(ps, f"{out}/Hand_R_{pose}{suffix}.glb", mirror_x=True)
            export(ps, f"{out}/Hand_L_{pose}{suffix}.glb", mirror_x=False)
    print("ok")
