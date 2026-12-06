#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Nezavisna verifikacija proračuna iz poglavlja 6 (Višedimenzijski problemi).

Skripta ne koristi kod iz `book/Chapter6.cs` — sve matrice se ponovo formiraju
iz formulacija u knjizi, da bi se brojevi u tekstu provjerili nezavisno.

Pokreće se sa:  python3 docs/verifikacija-poglavlje-6.py
"""

import numpy as np

LAMBDA = 50.0        # W/(m·°C)
ALPHA = 200.0        # W/(m²·°C)
T_INF = 20.0         # °C


# ---------------------------------------------------------------------------
# 1. Zadatak 6.01 — osno-simetrični cilindar, 4 linearna trougla
# ---------------------------------------------------------------------------
def zadatak_6_01():
    print("=" * 72)
    print("ZADATAK 6.01 — osno-simetrični cilindar (R=0.05, H=0.20)")
    print("=" * 72)

    def element(pts):
        (r1, z1), (r2, z2), (r3, z3) = pts
        # [J] = [[dr/dξ, dz/dξ], [dr/dη, dz/dη]],  N = (1-ξ-η, ξ, η)
        J = np.array([[r2 - r1, z2 - z1], [r3 - r1, z3 - z1]])
        det = np.linalg.det(J)
        dN = np.array([[-1, 1, 0], [-1, 0, 1]])   # redovi: ∂/∂ξ, ∂/∂η
        B = np.linalg.inv(J) @ dN
        rc = (r1 + r2 + r3) / 3
        return det, B, rc

    pts = {
        "e1": [(0, 0), (0.025, 0), (0.025, 0.20)],
        "e2": [(0, 0), (0.025, 0.20), (0, 0.20)],
        "e3": [(0.025, 0), (0.05, 0), (0.05, 0.20)],
        "e4": [(0.025, 0), (0.05, 0.20), (0.025, 0.20)],
    }
    conn = {"e1": [0, 1, 4], "e2": [0, 4, 3], "e3": [1, 2, 5], "e4": [1, 5, 4]}

    K1 = {}
    for name, p in pts.items():
        det, B, rc = element(p)
        A = det / 2
        K1[name] = 2 * np.pi * LAMBDA * A * rc * (B.T @ B)
        print(f"\n{name}: det[J]={det:.4f}  r_c={rc:.6f}")
        print("  B =", np.round(B, 3).tolist())
        print("  K1=", np.round(K1[name], 3).tolist())

    # Konvekcija na lateralnoj ivici (r = R, L = H), 2-point Gauss
    R, H = 0.05, 0.20
    g = 1 / np.sqrt(3)
    N1, N2 = np.array([(1 - g) / 2, (1 + g) / 2]), np.array([(1 + g) / 2, (1 - g) / 2])
    K2 = 2 * np.pi * ALPHA * R * H / 2 * (np.outer(N1, N1) + np.outer(N2, N2))
    f2 = 2 * np.pi * ALPHA * T_INF * R * H / 2 * (N1 + N2)
    print("\nK2 (lateralna ivica) =", np.round(K2, 3).tolist())
    print("f  (lateralna ivica) =", np.round(f2, 3).tolist())

    # Sklapanje
    K = np.zeros((6, 6))
    F = np.zeros(6)
    for name, idx in conn.items():
        for a in range(3):
            for b in range(3):
                K[idx[a], idx[b]] += K1[name][a, b]
    K[2, 2] += K2[0, 0]; K[5, 5] += K2[1, 1]
    K[2, 5] += K2[0, 1]; K[5, 2] += K2[1, 0]
    F[2] += f2[0]; F[5] += f2[1]

    print("\nGlobalna [K] =", np.round(K, 3).tolist())
    print("{f} =", np.round(F, 3).tolist())

    # Dirichlet: čvorovi 1-3 = 200 °C
    Kff = K[3:, 3:]
    rhs = F[3:] - K[3:, :3] @ np.full(3, 200.0)
    print("\n[K_ff] =", np.round(Kff, 3).tolist())
    print("{f_tilde} =", np.round(rhs, 3).tolist())
    th = np.linalg.solve(Kff, rhs)
    print("Rješenje ϑ4..ϑ6 =", np.round(th, 3).tolist(), "°C")
    return th


# ---------------------------------------------------------------------------
# 2. Konvergencija za 6.01 — mreža četverouglova + 1D analitika (fin)
# ---------------------------------------------------------------------------
def konvergencija_6_01():
    print()
    print("=" * 72)
    print("ZADATAK 6.01 — konvergencija i analitička kontrola (1D rebro)")
    print("=" * 72)
    R, H = 0.05, 0.20
    g = 1 / np.sqrt(3)
    gq = [(-g, -g), (g, -g), (g, g), (-g, g)]

    def solve(nr, nz):
        r = np.linspace(0, R, nr + 1)
        z = np.linspace(0, H, nz + 1)
        N = (nr + 1) * (nz + 1)
        idx = lambda i, j: i * (nz + 1) + j
        K = np.zeros((N, N)); F = np.zeros(N)

        for i in range(nr):
            for j in range(nz):
                rn = np.array([r[i], r[i + 1], r[i + 1], r[i]])
                zn = np.array([z[j], z[j], z[j + 1], z[j + 1]])
                Ke = np.zeros((4, 4))
                for xi, eta in gq:
                    dN = np.array([[-(1 - eta), (1 - eta), (1 + eta), -(1 + eta)],
                                   [-(1 - xi), -(1 + xi), (1 + xi), (1 - xi)]]) / 4
                    J = np.array([[dN[0] @ rn, dN[1] @ rn],
                                  [dN[0] @ zn, dN[1] @ zn]])
                    det = np.linalg.det(J)
                    B = np.linalg.inv(J) @ dN
                    Nf = np.array([(1 - xi) * (1 - eta), (1 + xi) * (1 - eta),
                                   (1 + xi) * (1 + eta), (1 - xi) * (1 + eta)]) / 4
                    Ke += LAMBDA * (B.T @ B) * det * (Nf @ rn)
                Ke *= 2 * np.pi
                nodes = [idx(i, j), idx(i + 1, j), idx(i + 1, j + 1), idx(i, j + 1)]
                for a in range(4):
                    for b in range(4):
                        K[nodes[a], nodes[b]] += Ke[a, b]

        # konvekcija na r = R
        for j in range(nz):
            Ke = np.zeros((2, 2)); fe = np.zeros(2)
            for xi in (-g, g):
                Nf = np.array([(1 - xi) / 2, (1 + xi) / 2])
                y = (H / nz) / 2
                Ke += 2 * np.pi * ALPHA * np.outer(Nf, Nf) * R * y
                fe += 2 * np.pi * ALPHA * T_INF * Nf * R * y
            nodes = [idx(nr, j), idx(nr, j + 1)]
            for a in range(2):
                for b in range(2):
                    K[nodes[a], nodes[b]] += Ke[a, b]
                F[nodes[a]] += fe[a]

        # Dirichlet na dnu (z = 0)
        for i in range(nr + 1):
            k = idx(i, 0)
            F -= K[:, k] * 200.0
            K[:, k] = 0.0; K[k, :] = 0.0
            K[k, k] = 1.0; F[k] = 200.0

        T = np.linalg.solve(K, F)
        return T, [T[idx(i, nz)] for i in range(nr + 1)]

    for nr, nz in [(2, 1), (4, 4), (8, 8), (16, 16), (24, 24)]:
        T, top = solve(nr, nz)
        print(f"  mreža {nr:2d}x{nz:2d}: min={T.min():6.2f}  "
              f"vrh(r=0)={top[0]:6.2f}  vrh(r=R)={top[-1]:6.2f}  °C")

    # 1D rebro (adiabatski vrh): ϑ(L) = ϑ∞ + (ϑ0-ϑ∞)/cosh(mH)
    m = np.sqrt(2 * ALPHA / (LAMBDA * R))
    tip = T_INF + (200.0 - T_INF) / np.cosh(m * H)
    print(f"\n  1D rebro: m = sqrt(2α/(λR)) = {m:.4f} 1/m, mH = {m*H:.4f}")
    print(f"  ϑ_vrh (1D rebro) = {tip:.2f} °C")


# ---------------------------------------------------------------------------
# 3. Zadatak 6.03 — 3D kocka, 1 trilinearni heksaedar
# ---------------------------------------------------------------------------
def zadatak_6_03():
    print()
    print("=" * 72)
    print("ZADATAK 6.03 — kocka a=0.1, 8-čvorni heksaedar")
    print("=" * 72)

    a = 0.1
    sig = [(-1, -1, -1), (1, -1, -1), (1, 1, -1), (-1, 1, -1),
           (-1, -1, 1), (1, -1, 1), (1, 1, 1), (-1, 1, 1)]
    g = 1 / np.sqrt(3)
    pts = [(x, y, z) for x in (-g, g) for y in (-g, g) for z in (-g, g)]

    J = np.eye(3) * a / 2
    detJ = (a / 2) ** 3
    Ji = np.linalg.inv(J)

    K1 = np.zeros((8, 8))
    for xi, eta, ze in pts:
        B = np.zeros((3, 8))
        for i, (si, ei, ci) in enumerate(sig):
            B[0, i] = si / 8 * (1 + ei * eta) * (1 + ci * ze)
            B[1, i] = ei / 8 * (1 + si * xi) * (1 + ci * ze)
            B[2, i] = ci / 8 * (1 + si * xi) * (1 + ei * eta)
        B = Ji @ B
        K1 += LAMBDA * (B.T @ B) * detJ

    print("  K1 red 1 =", np.round(K1[0], 3).tolist())
    print("  diag(K1) =", np.round(np.diag(K1), 3).tolist())

    # Konvekcija na gornjoj strani (ζ=+1), 2x2 Gauss
    K2 = np.zeros((8, 8)); F = np.zeros(8)
    top = [4, 5, 6, 7]
    for xi, eta in [(-g, -g), (g, -g), (g, g), (-g, g)]:
        N = np.array([(1 - xi) * (1 - eta), (1 + xi) * (1 - eta),
                      (1 + xi) * (1 + eta), (1 - xi) * (1 + eta)]) / 4
        dA = (a / 2) ** 2
        for A, i in enumerate(top):
            for B_, j in enumerate(top):
                K2[i, j] += ALPHA * N[A] * N[B_] * dA
            F[i] += ALPHA * T_INF * N[A] * dA

    print("  K2 (vrh) =", np.round(K2[4:, 4:], 3).tolist())
    print("  {f} =", np.round(F, 3).tolist())

    K = K1 + K2
    Kff = K[4:, 4:]
    rhs = F[4:] - K[4:, :4] @ np.full(4, 100.0)
    print("  {f_tilde} =", np.round(rhs, 3).tolist())
    print("  suma reda K_ff =", np.round(Kff.sum(axis=1), 3).tolist())
    th = np.linalg.solve(Kff, rhs)
    print("  ϑ5..ϑ8 =", np.round(th, 3).tolist(), "°C")

    # analitički: ϑ(z) = 100 - 80(α/λ)z/(1+(α/λ)a)
    k = ALPHA / LAMBDA
    print(f"  analitički ϑ(a) = {100 - 80*k*a/(1+k*a):.2f} °C")


if __name__ == "__main__":
    zadatak_6_01()
    konvergencija_6_01()
    zadatak_6_03()
