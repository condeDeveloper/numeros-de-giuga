using System.Numerics;

namespace Conde.Giuga;

/// <summary>
/// Dois juizes que nao conversam com o crivo:
///  - a definicao, fatorando cada numero por divisao e testando p | n/p - 1;
///  - a soma de Sondow (2014): um composto n e de Giuga se e so se a soma de i^phi(n),
///    de i = 1 ate n - 1, deixa resto -1 na divisao por n.
/// E a lista da OEIS (A007850), para o que nenhum dos dois alcanca.
/// </summary>
public static class Juiz
{
    /// <summary>Fatores primos distintos por divisao, e se algum se repete.</summary>
    public static (List<ulong> primos, bool repete) Fatores(ulong n)
    {
        var r = new List<ulong>();
        bool repete = false;
        for (ulong d = 2; d * d <= n; d++)
        {
            if (n % d != 0) continue;
            r.Add(d);
            n /= d;
            if (n % d == 0) { repete = true; while (n % d == 0) n /= d; }
        }
        if (n > 1) r.Add(n);
        return (r, repete);
    }

    /// <summary>A definicao: composto e todo primo p de n divide n/p - 1.</summary>
    public static bool PelaDefinicao(ulong n)
    {
        if (n < 4) return false;
        var (primos, _) = Fatores(n);
        if (primos.Count == 1 && primos[0] == n) return false; // primo
        return primos.All(p => (n / p - 1) % p == 0);
    }

    static ulong Phi(ulong n)
    {
        ulong r = n;
        foreach (var p in Fatores(n).primos) r = r / p * (p - 1);
        return r;
    }

    static ulong PotMod(ulong b, ulong e, ulong m)
    {
        ulong r = 1 % m;
        b %= m;
        while (e > 0)
        {
            if ((e & 1) != 0) r = (ulong)((UInt128)r * b % m);
            b = (ulong)((UInt128)b * b % m);
            e >>= 1;
        }
        return r;
    }

    /// <summary>A soma de Sondow: i^phi(n) de 1 ate n - 1, modulo n.</summary>
    public static ulong SomaDeSondow(ulong n)
    {
        ulong f = Phi(n), s = 0;
        for (ulong i = 1; i < n; i++) s = (s + PotMod(i, f, n)) % n;
        return s;
    }

    /// <summary>Composto e a soma de Sondow da -1.</summary>
    public static bool PorSondow(ulong n)
    {
        if (n < 4) return false;
        var (primos, repete) = Fatores(n);
        if (primos.Count == 1 && !repete) return false; // primo
        return SomaDeSondow(n) == n - 1;
    }

    /// <summary>
    /// O k de n: a soma de 1/p pelos primos de n, menos 1/n. Para os de Giuga ela e inteira.
    /// Devolve o numerador e o denominador da fracao (sum n/p - 1) / n reduzida.
    /// </summary>
    public static (BigInteger num, BigInteger den) Soma(BigInteger n, IEnumerable<BigInteger> primos)
    {
        BigInteger num = -1;
        foreach (var p in primos) num += n / p;
        var g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(num), n);
        return (num / g, n / g);
    }

    /// <summary>A007850 inteira, do b-file da OEIS (12 termos).</summary>
    public static readonly BigInteger[] Oeis =
    {
        30, 858, 1722, 66198, 2214408306, 24423128562, 432749205173838, 14737133470010574,
        550843391309130318, BigInteger.Parse("244197000982499715087866346"),
        BigInteger.Parse("554079914617070801288578559178"),
        BigInteger.Parse("1910667181420507984555759916338506"),
    };
}
