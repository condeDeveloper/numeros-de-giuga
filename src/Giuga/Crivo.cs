using System.Collections.Concurrent;

namespace Conde.Giuga;

/// <summary>
/// Os numeros de Giuga por um crivo que nao fatora ninguem.
///
/// n e de Giuga quando e composto e todo primo p que divide n divide tambem n/p - 1. Escrito
/// de outro jeito: n = p (1 + j p), ou seja, n deixa resto p na divisao por p². Esses primos
/// sao os "bons" de n, e todo primo bom e menor que a raiz de n (n >= p + p²).
///
/// O crivo anda, para cada primo p, de p² em p² a partir de p + p², multiplicando p no
/// produto dos bons de cada n. No fim, n e de Giuga quando o produto dos bons e o proprio n:
/// todo fator primo de n e bom e nenhum aparece ao quadrado (p² divide n - p, nao n). O custo
/// e a soma de N/p², perto de 0,45 N passos.
/// </summary>
public static class Crivo
{
    const int Bloco = 1 << 20;

    public static int[] PrimosAte(int n)
    {
        var composto = new bool[n + 1];
        var r = new List<int>();
        for (int i = 2; i <= n; i++)
        {
            if (composto[i]) continue;
            r.Add(i);
            for (long j = (long)i * i; j <= n; j += i) composto[j] = true;
        }
        return r.ToArray();
    }

    /// <summary>Os numeros de Giuga ate N, em ordem.</summary>
    public static List<ulong> Ate(ulong limite)
    {
        int raiz = (int)Math.Sqrt((double)limite) + 2;
        var primos = PrimosAte(raiz);
        long blocos = (long)(limite / Bloco) + 1;
        var achados = new ConcurrentBag<ulong>();
        Parallel.For(0L, blocos, () => new ulong[Bloco], (b, _, produto) =>
        {
            ulong ini = (ulong)b * Bloco;
            ulong fim = Math.Min(ini + Bloco - 1, limite);
            int tamanho = (int)(fim - ini + 1);
            Array.Fill(produto, 1UL, 0, tamanho);
            foreach (int pi in primos)
            {
                ulong p = (ulong)pi, pp = p * p;
                if (p + pp > fim) break;
                // o primeiro n >= max(ini, p + p²) com n = p (mod p²)
                ulong de = Math.Max(ini, p + pp);
                ulong n = p + (de - p + pp - 1) / pp * pp;
                for (; n <= fim; n += pp) produto[n - ini] *= p;
            }
            for (int k = 0; k < tamanho; k++)
                if (produto[k] != 1 && produto[k] == ini + (ulong)k) achados.Add(ini + (ulong)k);
            return produto;
        }, _ => { });
        return achados.OrderBy(x => x).ToList();
    }
}
