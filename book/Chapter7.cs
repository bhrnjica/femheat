using femheat;

namespace Book
{
    internal class Chapter7
    {
        // ====================================================================
        // Zadatak 7.02: 1D nestacionarni stap — Mesh1D + theta-metoda
        // Aluminijski stap L=0.1m, A=0.01m2, λ=50, ρcp=6e6
        // 2 linearna KE, Dirichlet 200°C / 20°C, pocetno 20°C
        // Eksplicitni Euler i Crank-Nicolson, dt=5s
        // ====================================================================
        public static void Zadatak_07_02()
        {
            Console.WriteLine("=== Zadatak 7.02: 1D nestacionarni stap ===");
            Console.WriteLine("Eksplicitna Eulerova + Crank-Nicolsonova shema\n");

            // ---------- 1. Fizicki parametri ----------
            double L = 0.1;           // m
            double A = 0.01;          // m2
            double lambda = 50.0;     // W/(m·°C)
            double rho_cp = 6.0e6;    // J/(m3·°C)
            double theta_left = 200.0;
            double theta_right = 20.0;
            double l = L / 2.0;       // duzina elementa = 0.05 m

            // ---------- 2. Mreza: 2 linijska KE, 3 cvora ----------
            var nodes = new Node[]
            {
                new Node("1", 0.00, 0.0),
                new Node("2", 0.05, 0.0),
                new Node("3", 0.10, 0.0),
            };

            var elements = new FiniteElement[]
            {
                new() { nodes = new[] { nodes[0], nodes[1] },
                        ft = FEType.Line, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[1], nodes[2] },
                        ft = FEType.Line, fo = FEOrder.Linear },
            };

            double[] conductivities = { lambda, lambda };
            double[] areas = { A, A };

            var mesh = new Mesh1D(elements, conductivities, areas)
            {
                HeatSource = 0.0,
                LeftHeatFlux = 0.0,
                RightConvectionCoeff = 0.0,
            };

            // ---------- 3. [K] iz Mesh1D ----------
            var (K_static, F_static) = mesh.Assemble();
            int n = mesh.NodeCount;
            Console.WriteLine($"Broj elemenata: {mesh.ElementCount}, cvorova: {n}");

            // ---------- 4. Konzistentna matrica kapaciteta [C] ----------
            double[,] C = new double[n, n];
            double Ce_coeff = rho_cp * A * l / 6.0;  // 500
            for (int e = 0; e < elements.Length; e++)
            {
                int i = e;
                int j = e + 1;
                C[i, i] += 2.0 * Ce_coeff;
                C[i, j] += 1.0 * Ce_coeff;
                C[j, i] += 1.0 * Ce_coeff;
                C[j, j] += 2.0 * Ce_coeff;
            }

            // ---------- 5. Reducirani sistem za slobodni cvor ----------
            // Cvorovi 1 i 3 su zadati (Dirichletovi uvjeti), pa se njihovi
            // doprinosi prenose na desnu stranu:
            //     C22*theta2' + K22*theta2 = R
            int freeNode = 1;                         // 0-based: cvor 2
            double K22 = K_static[freeNode, freeNode];
            double C22 = C[freeNode, freeNode];
            double R = -(K_static[freeNode, 0] * theta_left
                       + K_static[freeNode, 2] * theta_right);
            double dt_kr = 2.0 * C22 / K22;           // kriticni korak: 200 s

            Console.WriteLine($"  Reducirani sistem: C22 = {C22}, K22 = {K22}, R = {R}");
            Console.WriteLine($"  Kriticni korak (eksplicitna shema): dt_kr = {dt_kr} s");

            // ---------- 6. Vremenska integracija ----------
            double dt = 5.0;
            int nSteps = 30;                          // 30 x 5 s = 150 s
            Console.WriteLine($"  dt = {dt} s, nSteps = {nSteps}");
            Console.WriteLine("  Stacionarno: theta2(t->inf) = 110.00 °C\n");

            // --- Eksplicitni Euler (theta = 0) ---
            Console.WriteLine("--- Eksplicitni Euler ---");
            Console.WriteLine("    t [s]  |  theta2 [°C]");
            Console.WriteLine("  ---------|-------------");
            double theta2 = 20.0;
            for (int step = 0; step <= nSteps; step++)
            {
                if (step == 0 || step <= 3 || step % 10 == 0)
                    Console.WriteLine($"  {step * dt,7:F0}  |  {theta2,8:F4}");
                Csv.Row("zad_07_02_euler", "t;theta2", step * dt, theta2);
                if (step < nSteps)
                    theta2 += dt * (R - K22 * theta2) / C22;
            }
            double thetaExp = theta2;

            // --- Crank-Nicolson (theta = 0.5) ---
            double thetaScheme = 0.5;
            double Acn = C22 / dt + thetaScheme * K22;
            Console.WriteLine("\n--- Crank-Nicolson ---");
            Console.WriteLine("    t [s]  |  theta2 [°C]");
            Console.WriteLine("  ---------|-------------");
            theta2 = 20.0;
            for (int step = 0; step <= nSteps; step++)
            {
                if (step == 0 || step <= 3 || step % 10 == 0)
                    Console.WriteLine($"  {step * dt,7:F0}  |  {theta2,8:F4}");
                Csv.Row("zad_07_02_cn", "t;theta2", step * dt, theta2);
                if (step < nSteps)
                {
                    double rhs = (C22 / dt - (1.0 - thetaScheme) * K22) * theta2 + R;
                    theta2 = rhs / Acn;
                }
            }
            double thetaCn = theta2;

            // ---------- 7. Poredjenje ----------
            double tau = C22 / K22;                   // vremenska konstanta: 100 s
            double thetaAnalytic = 110.0 - 90.0 * Math.Exp(-nSteps * dt / tau);
            Console.WriteLine("\n--- Usporedba shema (t = 150 s) ---");
            Console.WriteLine($"  Eksplicitni Euler: theta2 = {thetaExp:F4} °C");
            Console.WriteLine($"  Crank-Nicolson:    theta2 = {thetaCn:F4} °C");
            Console.WriteLine($"  Analiticko:        theta2 = {thetaAnalytic:F4} °C");

            Console.WriteLine("\n=== Kraj zadatka 7.02 ===");
        }

        // ====================================================================
        // Zadatak 7.03: Sistem s koncentrisanim kapacitetom — čelična kugla
        // R=0.02m, λ=50, ρcp=4e6, θ0=500°C, θ∞=25°C, α=30
        // Biotov broj, analiticko rjesenje, eksplicitni Euler
        // ====================================================================
        public static void Zadatak_07_03()
        {
            Console.WriteLine("=== Zadatak 7.03: Koncentrisani kapacitet — kugla ===");
            Console.WriteLine("Biotov broj + analiticko + numericko rjesenje\n");

            // ---------- 1. Parametri ----------
            double R = 0.02;            // m
            double lambda = 50.0;       // W/(m·°C)
            double rho_cp = 4.0e6;      // J/(m3·°C)
            double theta0 = 500.0;      // °C
            double theta_inf = 25.0;    // °C
            double alpha = 30.0;        // W/(m2·°C)

            // ---------- 2. Biotov broj ----------
            double Lc = R / 3.0;        // karakteristicna duzina za kuglu
            double Bi = alpha * Lc / lambda;
            Console.WriteLine($"  Lc = V/A = R/3 = {Lc:F6} m");
            Console.WriteLine($"  Bi = alpha*Lc/lambda = {Bi:F6}");
            Console.WriteLine($"  Bi {(Bi < 0.1 ? "<" : ">")} 0.1 "
                + $"→ model {(Bi < 0.1 ? "JE" : "NIJE")} opravdan\n");

            // ---------- 3. Analiticko rjesenje ----------
            double V = 4.0 / 3.0 * Math.PI * Math.Pow(R, 3);
            double A_surf = 4.0 * Math.PI * R * R;
            double tau = rho_cp * V / (alpha * A_surf);
            Console.WriteLine($"  V = {V:E3} m3,  A = {A_surf:E3} m2");
            Console.WriteLine($"  tau = rho*cp*V/(alpha*A) = {tau:F2} s\n");

            // ---------- 4. Numericko (eksplicitni Euler) ----------
            double dt = 10.0;
            int nSteps = 30;  // 30 × 10 = 300 s
            double theta_num = theta0;

            Console.WriteLine("   t [s]  |  theta_num  |  theta_an  |  greska");
            Console.WriteLine("  --------|-------------|------------|--------");
            for (int step = 0; step <= nSteps; step++)
            {
                double t = step * dt;
                double theta_an = theta_inf
                    + (theta0 - theta_inf) * Math.Exp(-t / tau);

                if (step <= 3 || step % 10 == 0)
                {
                    double err = Math.Abs(theta_num - theta_an);
                    Console.WriteLine(
                        $"  {t,7:F0}  |"
                        + $"    {theta_num,8:F2}  |"
                        + $"  {theta_an,8:F2}  |"
                        + $"  {err,6:F3}");
                }

                Csv.Row("zad_07_03", "t;num;an", t, theta_num, theta_an);

                // Eksplicitni Euler
                theta_num = theta_num
                    - dt / tau * (theta_num - theta_inf);
            }

            Console.WriteLine("\n=== Kraj zadatka 7.03 ===");
        }

        // ====================================================================
        // Zadatak 7.04: 2D nestacionarna ploca — 8 trouglova, eksplicitni Euler
        // L=0.6m, λ=1.4, ρcp=2e6, θ0=20°C, gornja ivica→100°C
        // Pracenje theta5(t) do stacionarnog stanja
        // ====================================================================
        public static void Zadatak_07_04()
        {
            Console.WriteLine("=== Zadatak 7.04: 2D nestacionarna ploca ===");
            Console.WriteLine("8 trouglova KE, eksplicitni Euler\n");

            // ---------- 1. Parametri ----------
            double lambda = 1.4;       // W/(m·°C)
            double rho_cp = 2.0e6;     // J/(m3·°C)
            double d = 1.0;            // m
            double L = 0.6;            // m
            double h = L / 2.0;        // 0.3 m
            double Ae = h * h / 2.0;   // povrsina trougla = 0.045 m2

            // ---------- 2. Cvorovi (3x3) ----------
            var nodes = new Node[]
            {
                new Node("1", 0.0, 0.0), new Node("2", h, 0.0),   new Node("3", L, 0.0),
                new Node("4", 0.0, h),   new Node("5", h, h),     new Node("6", L, h),
                new Node("7", 0.0, L),   new Node("8", h, L),     new Node("9", L, L),
            };

            // ---------- 3. 8 trouglova KE ----------
            var elements = new FiniteElement[]
            {
                new() { nodes = new[] { nodes[0], nodes[1], nodes[4] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[0], nodes[4], nodes[3] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[1], nodes[2], nodes[5] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[1], nodes[5], nodes[4] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[3], nodes[4], nodes[7] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[3], nodes[7], nodes[6] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[4], nodes[5], nodes[8] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[4], nodes[8], nodes[7] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
            };

            double[] conductivities = Enumerable.Repeat(lambda, 8).ToArray();

            var mesh = new Mesh2D(elements, conductivities)
            {
                Thickness = d,
                HeatSource = 0.0,
            };

            // ---------- 4. [K] ----------
            var (K, F) = mesh.Assemble();
            int n = mesh.NodeCount;
            Console.WriteLine($"Broj elemenata: {mesh.ElementCount}, cvorova: {n}");

            // ---------- 5. Koncentrisana [C] ----------
            double C_lump_per_node = rho_cp * Ae / 3.0 * d;  // 30000
            double[] C_lump = new double[n];
            foreach (var el in elements)
            {
                int i0 = Array.IndexOf(nodes, el.nodes[0]);
                int i1 = Array.IndexOf(nodes, el.nodes[1]);
                int i2 = Array.IndexOf(nodes, el.nodes[2]);
                C_lump[i0] += C_lump_per_node;
                C_lump[i1] += C_lump_per_node;
                C_lump[i2] += C_lump_per_node;
            }

            // ---------- 6. Dirichlet ----------
            // Donja (1,2,3)=20, Lijeva(4)+Desna(6)=20, Gornja(7,8,9)=100
            int[] fixedNodes = { 0, 1, 2, 3, 5, 6, 7, 8 };
            double[] theta = new double[n];
            for (int i = 0; i < n; i++) theta[i] = 20.0;
            theta[6] = theta[7] = theta[8] = 100.0;

            // ---------- 7. Eksplicitni Euler ----------
            double dt = 50.0;
            int nSteps = 4000;  // 4000 x 50 s = 200 000 s

            // Karakteristicni trenuci za ispis (do dostizanja stacionarnog stanja)
            int[] printTimes = { 0, 50, 100, 150, 200, 250, 500, 1000, 2500, 5000,
                                 10000, 25000, 50000, 75000, 100000, 150000, 200000 };
            int printIndex = 0;

            Console.WriteLine($"  dt = {dt} s,  nSteps = {nSteps}");
            Console.WriteLine("  Stacionarno MKE (Zad. 5.1): theta5 = 40.00 °C\n");
            Console.WriteLine("   t [s]    |  theta5 [°C]");
            Console.WriteLine("  ----------|-------------");

            for (int step = 0; step <= nSteps; step++)
            {
                double t = step * dt;
                if (printIndex < printTimes.Length
                    && Math.Abs(t - printTimes[printIndex]) < 1e-9)
                {
                    Console.WriteLine($"  {t,8:F0}  |    {theta[4],8:F3}");
                    printIndex++;
                }

                Csv.Row("zad_07_04", "t;theta5", t, theta[4]);

                // Racunaj theta_dot
                double[] theta_dot = new double[n];
                for (int i = 0; i < n; i++)
                {
                    if (fixedNodes.Contains(i)) continue;
                    double sum = 0;
                    for (int j = 0; j < n; j++)
                        sum += K[i, j] * theta[j];
                    theta_dot[i] = -sum / C_lump[i];
                }

                // Azuriraj
                for (int i = 0; i < n; i++)
                {
                    if (fixedNodes.Contains(i)) continue;
                    theta[i] += dt * theta_dot[i];
                }
            }

            Console.WriteLine($"\n  Krajnja temperatura: theta5 = {theta[4]:F2} °C");
            Console.WriteLine("  Stacionarno MKE (Zad. 5.1): theta5 = 40.00 °C");
            Console.WriteLine("\n=== Kraj zadatka 7.04 ===");
        }

        // ====================================================================
        // Zadatak 7.05: Kaljenje celicnog cilindra — osno-simetricno
        // R=0.0125m, H=0.05m, λ=50, ρcp=3.9e6, θ0=850°C
        // Temperaturski zavisan α(θ), eksplicitni Euler, dt=0.1s
        // Pracenje: centar, sredina, povrsina
        // Ref: Hrnjica & Behrem (2022)
        // ====================================================================
        public static void Zadatak_07_05()
        {
            Console.WriteLine("=== Zadatak 7.05: Kaljenje celicnog cilindra ===");
            Console.WriteLine("Osno-simetricna MKE, temperaturski zavisan α\n");

            // ---------- 1. Parametri ----------
            double R = 0.0125;         // m
            double H = 0.050;          // m
            double lambda = 50.0;      // W/(m·°C)
            double rho_cp = 3.9e6;     // J/(m3·°C)
            double theta0 = 850.0;     // °C
            double theta_inf = 25.0;   // °C

            // ---------- 2. Cvorovi (3x3) ----------
            double dr = R / 2.0;       // 0.00625 m
            double dz = H / 2.0;       // 0.025 m
            var nodes = new Node[]
            {
                new Node("1", 0, 0),      new Node("2", dr, 0),     new Node("3", R, 0),
                new Node("4", 0, dz),     new Node("5", dr, dz),    new Node("6", R, dz),
                new Node("7", 0, H),      new Node("8", dr, H),     new Node("9", R, H),
            };

            // ---------- 3. 8 trouglova KE ----------
            var elements = new FiniteElement[]
            {
                new() { nodes = new[] { nodes[0], nodes[1], nodes[4] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[0], nodes[4], nodes[3] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[1], nodes[2], nodes[5] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[1], nodes[5], nodes[4] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[3], nodes[4], nodes[7] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[3], nodes[7], nodes[6] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[4], nodes[5], nodes[8] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
                new() { nodes = new[] { nodes[4], nodes[8], nodes[7] },
                        ft = FEType.Triangle, fo = FEOrder.Linear },
            };

            double[] conductivities = Enumerable.Repeat(lambda, 8).ToArray();

            var mesh = new Mesh2D(elements, conductivities)
            {
                IsAxisymmetric = true,   // 2πr faktor !!!
                Thickness = 1.0,
                HeatSource = 0.0,
            };

            // ---------- 4. [K] (sa 2πr) ----------
            var (K, F) = mesh.Assemble();
            int n = mesh.NodeCount;
            Console.WriteLine($"Broj elemenata: {mesh.ElementCount}, cvorova: {n}");

            // ---------- 5. Koncentrisana matrica kapaciteta [C] ----------
            // Osno-simetrično: C_i = ρ·c_p·∫ 2πr·N_i dA.
            // Za linearni trougao: ∫ 2πr·N_i dA = 2π·A_e/12·(r_i + 3·rbar_e),
            // gdje je rbar_e = (r_1+r_2+r_3)/3 srednji radijus elementa.
            // Faktor 2πr mora biti i u [C], kao i u [K]; bez njega je
            // kapacitet ~2πr puta prevelik, pa je hlađenje nerealno sporo.
            double Ae = dr * dz / 2.0;  // 7.8125e-5 m2
            double[] C_lump = new double[n];
            foreach (var el in elements)
            {
                int i0 = Array.IndexOf(nodes, el.nodes[0]);
                int i1 = Array.IndexOf(nodes, el.nodes[1]);
                int i2 = Array.IndexOf(nodes, el.nodes[2]);
                double rBar = (nodes[i0].x + nodes[i1].x + nodes[i2].x) / 3.0;

                C_lump[i0] += rho_cp * 2.0 * Math.PI * Ae / 12.0 * (nodes[i0].x + 3.0 * rBar);
                C_lump[i1] += rho_cp * 2.0 * Math.PI * Ae / 12.0 * (nodes[i1].x + 3.0 * rBar);
                C_lump[i2] += rho_cp * 2.0 * Math.PI * Ae / 12.0 * (nodes[i2].x + 3.0 * rBar);
            }

            // ---------- 6. Temperaturski zavisan α ----------
            static double Alpha(double theta_s)
            {
                if (theta_s > 500.0)
                    return 250.0;
                else if (theta_s > 300.0)
                    return 250.0 + 1750.0 / 200.0 * (500.0 - theta_s);
                else if (theta_s > 100.0)
                    return 2000.0;
                else
                    return 2000.0 - 1200.0 / 75.0 * (100.0 - theta_s);
            }

            // ---------- 7. Konzistentne površine konvekcije ----------
            // Konzistentni vektor opterećenja po ivici: za linearnu ivicu
            // dužine L između čvorova (r_0,z_0) i (r_1,z_1) vrijedi
            //   A_0 = 2π·L·(r_0/3 + r_1/6),  A_1 = 2π·L·(r_0/6 + r_1/3).
            // Time je ukupna površina tačno 2πRH + 2πR² (bez prebrojavanja).
            double[] A_conv = new double[n];

            void AddEdge(int i, int j)
            {
                double L = Math.Sqrt(
                    Math.Pow(nodes[i].x - nodes[j].x, 2)
                    + Math.Pow(nodes[i].y - nodes[j].y, 2));
                double r0 = nodes[i].x;
                double r1 = nodes[j].x;

                A_conv[i] += 2.0 * Math.PI * L * (r0 / 3.0 + r1 / 6.0);
                A_conv[j] += 2.0 * Math.PI * L * (r0 / 6.0 + r1 / 3.0);
            }

            AddEdge(2, 5); AddEdge(5, 8);   // desna ivica, r = R
            AddEdge(6, 7); AddEdge(7, 8);   // gornja ivica, z = H
            AddEdge(0, 1); AddEdge(1, 2);   // donja ivica, z = 0

            // ---------- 8. Pocetni uvjet ----------
            double[] theta = new double[n];
            for (int i = 0; i < n; i++) theta[i] = theta0;

            // ---------- 9. Vremenska petlja ----------
            double dt = 0.1;
            int nSteps = 600;  // 60 s

            // Kljucni cvorovi za pracenje
            int centerNode = 0;   // cvor 1: r=0, z=0
            int midNode = 4;      // cvor 5: r=R/2, z=H/2
            int surfNode = 8;     // cvor 9: r=R, z=H

            Console.WriteLine($"  dt = {dt} s,  nSteps = {nSteps}");
            Console.WriteLine("  Pocetna temperatura: 850 °C\n");
            Console.WriteLine("   t [s] | theta_center | theta_mid | theta_surf");
            Console.WriteLine("  -------|--------------|-----------|----------");

            for (int step = 0; step <= nSteps; step++)
            {
                double t = step * dt;
                if (step % 60 == 0)
                    Console.WriteLine(
                        $"  {t,6:F1} |"
                        + $"    {theta[centerNode],7:F1}   |"
                        + $"   {theta[midNode],6:F1}   |"
                        + $"   {theta[surfNode],6:F1}");

                Csv.Row("zad_07_05", "t;center;mid;surf",
                    t, theta[centerNode], theta[midNode], theta[surfNode]);

                // --- Racunaj theta_dot (kondukcija) ---
                double[] theta_dot = new double[n];
                for (int i = 0; i < n; i++)
                {
                    double sumK = 0;
                    for (int j = 0; j < n; j++)
                        sumK += K[i, j] * theta[j];
                    theta_dot[i] = -sumK / C_lump[i];
                }

                // --- Konvekcija (α se ažurira na trenutnu temperaturu čvora) ---
                for (int i = 0; i < n; i++)
                {
                    if (A_conv[i] <= 0.0) continue;  // unutrašnji čvorovi i osa
                    double ai = Alpha(theta[i]);
                    theta_dot[i] -= ai * (theta[i] - theta_inf) * A_conv[i] / C_lump[i];
                }

                // --- Eksplicitni Euler ---
                for (int i = 0; i < n; i++)
                    theta[i] += dt * theta_dot[i];
            }

            Console.WriteLine("\n=== Kraj zadatka 7.05 ===");
        }
    }
}
