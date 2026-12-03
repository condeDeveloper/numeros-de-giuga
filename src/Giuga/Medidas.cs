using System.Numerics;

namespace Conde.Giuga;

/// <summary>Um numero de Giuga com os seus primos e a soma 1/p - 1/n.</summary>
public sealed record Linha(BigInteger N, List<ulong> Primos, BigInteger SomaNum, BigInteger SomaDen);

/// <summary>Os numeros do README.</summary>
public static class Medidas
{
    static readonly Dictionary<ulong, List<ulong>> cache = new();

    public static List<ulong> Ate(ulong n)
    {
        lock (cache)
        {
            if (!cache.TryGetValue(n, out var r)) cache[n] = r = Crivo.Ate(n);
            return r;
        }
    }

    /// <summary>Quantos ate cada potencia de 10, de 10^2 ate N.</summary>
    public static List<(ulong ate, int quantos)> PorDecada(ulong n)
    {
        var lista = Ate(n);
        var r = new List<(ulong, int)>();
        for (ulong d = 100; d <= n; d *= 10) r.Add((d, lista.Count(x => x <= d)));
        return r;
    }

    /// <summary>Cada numero, fatorado por divisao, com a soma de 1/p menos 1/n.</summary>
    public static Linha Analisa(ulong n)
    {
        var (primos, _) = Juiz.Fatores(n);
        var (num, den) = Juiz.Soma(n, primos.Select(p => (BigInteger)p));
        return new Linha(n, primos, num, den);
    }

    /// <summary>
    /// O juiz contra o crivo ate 'definicao' (fatorando todo n) e ate 'sondow' (a soma de i^phi).
    /// Devolve as listas que cada juiz acha.
    /// </summary>
    public static (List<ulong> crivo, List<ulong> definicao, List<ulong> sondow) Conferir(ulong definicao, ulong sondow)
    {
        var c = Crivo.Ate(definicao);
        var d = new List<ulong>();
        for (ulong n = 2; n <= definicao; n++) if (Juiz.PelaDefinicao(n)) d.Add(n);
        var s = new List<ulong>();
        for (ulong n = 2; n <= sondow; n++) if (Juiz.PorSondow(n)) s.Add(n);
        return (c, d, s);
    }
}
