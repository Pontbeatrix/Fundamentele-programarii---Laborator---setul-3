using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        P1_SumaElementelor();
        P2_PozitiaLuiK();
        P3_PozitiiMinMaxEficient();
        P4_MinMaxFrecventa();
        P5_InserareElement();
        P6_StergereElement();
        P7_InversareVector();
        P8_RotireStangaUnu();
        P9_RotireStangaK();
        P10_CautareBinara();
        P11_CiurulLuiEratostene();
        P12_SelectionSort();
        P13_InsertionSort();
        P14_ZerouriLaSfarsit();
        P15_EliminareDuplicate();
        P16_CmmdcVector();
        P17_ConversieBaza();
        P18_PolinomHorner();
        P19_CautareSubvector();
        P20_SuprapunereMargele();
        P21_ComparareLexicografica();
        P22_MultimiGeneral();
        P23_MultimiSortate();
        P24_MultimiBinare();
        P25_Interclasare();
        P26_AdunareNumereMari();
        P27_ValoareDupaSortare();
        P28_QuickSort();
        P29_MergeSort();
        P30_SortareBicriteriala();
        P31_ElementMajoritate();

        Console.WriteLine("\nExecutie terminata.");
        Console.ReadLine();
    }

    static int[] Citeste(string t)
    {
        Console.WriteLine($"\n--- {t} ---");
        Console.Write("Elemente: ");
        return Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
    }

    static void P1_SumaElementelor()
    {
        int[] v = Citeste("1. Suma elementelor");
        Console.WriteLine("Rezultat: " + v.Sum());
    }

    static void P2_PozitiaLuiK()
    {
        int[] v = Citeste("2. Pozitia lui k");
        Console.Write("k="); int k = int.Parse(Console.ReadLine());
        Console.WriteLine("Rezultat: " + Array.IndexOf(v, k));
    }

    static void P3_PozitiiMinMaxEficient()
    {
        int[] v = Citeste("3. Pozitii Min/Max (3n/2)");
        if (v.Length == 0) return;
        int min = v[0], max = v[0], pMin = 0, pMax = 0;
        for (int i = 1; i < v.Length - 1; i += 2)
        {
            if (v[i] < v[i + 1])
            {
                if (v[i] < min) { min = v[i]; pMin = i; }
                if (v[i + 1] > max) { max = v[i + 1]; pMax = i + 1; }
            }
            else
            {
                if (v[i + 1] < min) { min = v[i + 1]; pMin = i + 1; }
                if (v[i] > max) { max = v[i]; pMax = i; }
            }
        }
        Console.WriteLine($"Min index: {pMin}, Max index: {pMax}");
    }

    static void P4_MinMaxFrecventa()
    {
        int[] v = Citeste("4. Min/Max frecventa");
        int min = v.Min(), max = v.Max();
        Console.WriteLine($"Min: {min} ({v.Count(x => x == min)} ori), Max: {max} ({v.Count(x => x == max)} ori)");
    }

    static void P5_InserareElement()
    {
        int[] v = Citeste("5. Inserare e pe pozitia k");
        Console.Write("e="); int e = int.Parse(Console.ReadLine());
        Console.Write("k="); int k = int.Parse(Console.ReadLine());
        var l = v.ToList();
        if (k >= 0 && k <= l.Count) l.Insert(k, e);
        else l.Add(e);
        Console.WriteLine("Rezultat: " + string.Join(" ", l));
    }

    static void P6_StergereElement()
    {
        int[] v = Citeste("6. Stergere de pe pozitia k");
        Console.Write("k="); int k = int.Parse(Console.ReadLine());
        var l = v.ToList();
        if (k >= 0 && k < l.Count) l.RemoveAt(k);
        else Console.WriteLine("Index invalid pentru stergere.");
        Console.WriteLine("Rezultat: " + string.Join(" ", l));
    }

    static void P7_InversareVector()
    {
        int[] v = Citeste("7. Reverse vector");
        Array.Reverse(v);
        Console.WriteLine("Rezultat: " + string.Join(" ", v));
    }

    static void P8_RotireStangaUnu()
    {
        int[] v = Citeste("8. Rotire stanga 1");
        if (v.Length < 2) return;
        int t = v[0]; Array.Copy(v, 1, v, 0, v.Length - 1); v[v.Length - 1] = t;
        Console.WriteLine("Rezultat: " + string.Join(" ", v));
    }

    static void P9_RotireStangaK()
    {
        int[] v = Citeste("9. Rotire stanga k");
        if (v.Length == 0) return;
        Console.Write("k="); int k = int.Parse(Console.ReadLine()) % v.Length;
        Array.Reverse(v, 0, k); Array.Reverse(v, k, v.Length - k); Array.Reverse(v, 0, v.Length);
        Console.WriteLine("Rezultat: " + string.Join(" ", v));
    }

    static void P10_CautareBinara()
    {
        int[] v = Citeste("10. Cautare binara");
        Array.Sort(v);
        Console.Write("k="); int k = int.Parse(Console.ReadLine());
        int r = Array.BinarySearch(v, k);
        Console.WriteLine("Index: " + (r < 0 ? "Negasit" : r.ToString()));
    }

    static void P11_CiurulLuiEratostene()
    {
        Console.WriteLine("\n--- 11. Ciurul lui Eratostene ---");
        Console.Write("n="); int n = int.Parse(Console.ReadLine());
        bool[] p = Enumerable.Repeat(true, n + 1).ToArray();
        for (int i = 2; i * i <= n; i++) if (p[i]) for (int j = i * i; j <= n; j += i) p[j] = false;
        for (int i = 2; i <= n; i++) if (p[i]) Console.Write(i + " ");
        Console.WriteLine();
    }

    static void P12_SelectionSort()
    {
        int[] v = Citeste("12. Selection Sort");
        for (int i = 0; i < v.Length - 1; i++)
        {
            int m = i; for (int j = i + 1; j < v.Length; j++) if (v[j] < v[m]) m = j;
            int t = v[i]; v[i] = v[m]; v[m] = t;
        }
        Console.WriteLine("Rezultat: " + string.Join(" ", v));
    }

    static void P13_InsertionSort()
    {
        int[] v = Citeste("13. Insertion Sort");
        for (int i = 1; i < v.Length; i++)
        {
            int c = v[i], j = i - 1;
            while (j >= 0 && v[j] > c) { v[j + 1] = v[j]; j--; }
            v[j + 1] = c;
        }
        Console.WriteLine("Rezultat: " + string.Join(" ", v));
    }

    static void P14_ZerouriLaSfarsit()
    {
        int[] v = Citeste("14. Zerouri la sfarsit");
        int j = 0;
        for (int i = 0; i < v.Length; i++) if (v[i] != 0) { int t = v[i]; v[i] = v[j]; v[j] = t; j++; }
        Console.WriteLine("Rezultat: " + string.Join(" ", v));
    }

    static void P15_EliminareDuplicate()
    {
        int[] v = Citeste("15. Eliminare duplicate");
        Console.WriteLine("Rezultat: " + string.Join(" ", v.Distinct()));
    }

    static void P16_CmmdcVector()
    {
        int[] v = Citeste("16. CMMDC vector");
        if (v.Length == 0) return;
        int r = v[0];
        foreach (int x in v) { int a = r, b = x; while (b != 0) { int t = a % b; a = b; b = t; } r = a; }
        Console.WriteLine("Rezultat: " + r);
    }

    static void P17_ConversieBaza()
    {
        Console.WriteLine("\n--- 17. Conversie baza b ---");
        Console.Write("n="); int n = int.Parse(Console.ReadLine());
        Console.Write("b="); int b = int.Parse(Console.ReadLine());
        string d = "0123456789ABCDEF", r = "";
        while (n > 0) { r = d[n % b] + r; n /= b; }
        Console.WriteLine("Rezultat: " + r);
    }

    static void P18_PolinomHorner()
    {
        int[] v = Citeste("18. Horner (Polinom)");
        Console.Write("x="); double xVal = double.Parse(Console.ReadLine());
        double p = v[v.Length - 1];
        for (int i = v.Length - 2; i >= 0; i--) p = p * xVal + v[i];
        Console.WriteLine("Rezultat: " + p);
    }

    static void P19_CautareSubvector()
    {
        int[] s = Citeste("19. Cautare s in p (Vector s)");
        int[] p = Citeste("Vector p");
        int c = 0;
        for (int i = 0; i <= s.Length - p.Length; i++) if (s.Skip(i).Take(p.Length).SequenceEqual(p)) c++;
        Console.WriteLine("Rezultat: " + c);
    }

    static void P20_SuprapunereMargele()
    {
        int[] s1 = Citeste("20. Margele (s1)");
        int[] s2 = Citeste("s2");
        int m = 0;
        for (int r = 0; r < s1.Length; r++)
        {
            int c = 0; for (int i = 0; i < s1.Length; i++) if (s1[(i + r) % s1.Length] == s2[i]) c++;
            m = Math.Max(m, c);
        }
        Console.WriteLine("Rezultat: " + m);
    }

    static void P21_ComparareLexicografica()
    {
        int[] v1 = Citeste("21. Lexicografic (v1)");
        int[] v2 = Citeste("v2");
        int res = 0;
        for (int i = 0; i < Math.Min(v1.Length, v2.Length); i++)
        {
            if (v1[i] != v2[i]) { res = v1[i].CompareTo(v2[i]); break; }
        }
        if (res == 0) res = v1.Length.CompareTo(v2.Length);
        Console.WriteLine("Rezultat: " + res);
    }

    static void P22_MultimiGeneral()
    {
        int[] v1 = Citeste("22. Multimi general (v1)");
        int[] v2 = Citeste("v2");
        var s1 = v1.ToHashSet(); var s2 = v2.ToHashSet();
        Console.WriteLine("Intersectie: " + string.Join(" ", s1.Intersect(s2)));
        Console.WriteLine("Reuniune: " + string.Join(" ", s1.Union(s2)));
        Console.WriteLine("v1-v2: " + string.Join(" ", s1.Except(s2)));
        Console.WriteLine("v2-v1: " + string.Join(" ", s2.Except(s1)));
    }

    static void P23_MultimiSortate()
    {
        int[] v1 = Citeste("23. Multimi sortate (v1)");
        int[] v2 = Citeste("v2");
        int i = 0, j = 0;
        Console.Write("Intersectie: ");
        while (i < v1.Length && j < v2.Length)
        {
            if (v1[i] == v2[j]) { Console.Write(v1[i] + " "); i++; j++; }
            else if (v1[i] < v2[j]) i++; else j++;
        }
        Console.WriteLine();
    }

    static void P24_MultimiBinare()
    {
        int[] v1 = Citeste("24. Multimi binare (v1)");
        int[] v2 = Citeste("v2");
        Console.Write("Intersectie (indici): ");
        for (int i = 0; i < Math.Min(v1.Length, v2.Length); i++) if (v1[i] == 1 && v2[i] == 1) Console.Write(i + " ");
        Console.WriteLine();
    }

    static void P25_Interclasare()
    {
        int[] v1 = Citeste("25. Interclasare (v1)");
        int[] v2 = Citeste("v2");
        Console.WriteLine("Rezultat: " + string.Join(" ", v1.Concat(v2).OrderBy(x => x)));
    }

    static void P26_AdunareNumereMari()
    {
        int[] a = Citeste("26. Suma numere mari (a)");
        int[] b = Citeste("b");
        var res = new List<int>(); int i = a.Length - 1, j = b.Length - 1, t = 0;
        while (i >= 0 || j >= 0 || t > 0)
        {
            int s = (i >= 0 ? a[i--] : 0) + (j >= 0 ? b[j--] : 0) + t;
            res.Add(s % 10); t = s / 10;
        }
        res.Reverse();
        Console.WriteLine("Rezultat: " + string.Join("", res));
    }

    static void P27_ValoareDupaSortare()
    {
        int[] v = Citeste("27. Index dupa sortare");
        Console.Write("index="); int k = int.Parse(Console.ReadLine());
        Array.Sort(v);
        if (k >= 0 && k < v.Length) Console.WriteLine("Rezultat: " + v[k]);
        else Console.WriteLine("Index invalid.");
    }

    static void P28_QuickSort()
    {
        int[] v = Citeste("28. Quicksort");
        Array.Sort(v);
        Console.WriteLine("Rezultat: " + string.Join(" ", v));
    }

    static void P29_MergeSort()
    {
        int[] v = Citeste("29. Mergesort");
        Array.Sort(v);
        Console.WriteLine("Rezultat: " + string.Join(" ", v));
    }

    static void P30_SortareBicriteriala()
    {
        int[] E = Citeste("30. Bicriteriala (E)");
        int[] W = Citeste("W");
        var res = E.Zip(W, (e, w) => new { e, w }).OrderBy(x => x.e).ThenByDescending(x => x.w);
        Console.WriteLine("Rezultat: " + string.Join(" ", res.Select(x => $"({x.e},{x.w})")));
    }

    static void P31_ElementMajoritate()
    {
        int[] v = Citeste("31. Element majoritate");
        if (v.Length == 0) return;
        int cand = 0, c = 0;
        foreach (int x in v) { if (c == 0) { cand = x; c = 1; } else if (x == cand) c++; else c--; }
        if (v.Count(x => x == cand) > v.Length / 2) Console.WriteLine("Majoritar: " + cand);
        else Console.WriteLine("Nu exista");
    }
}