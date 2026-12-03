using System.Diagnostics;
using System.Numerics;
using Conde.Giuga;

if (args.Length == 0)
{
    Console.WriteLine("medidor <decadas N|juiz|oeis|tudo>");
    return 1;
}

ulong N(int i, ulong padrao) => args.Length > i ? ulong.Parse(args[i]) : padrao;
int falhas = 0;

switch (args[0])
{
    case "decadas": Decadas(N(1, 10_000_000_000)); break;
    case "juiz": JuizContraCrivo(); break;
    case "oeis": DaOeis(); break;
    case "tudo": Decadas(25_000_000_000); JuizContraCrivo(); DaOeis(); break;
    default:
        Console.WriteLine($"nao conheco '{args[0]}'");
        return 1;
}
return falhas == 0 ? 0 : 1;

void Decadas(ulong n)
{
    var t = Stopwatch.StartNew();
    var lista = Medidas.Ate(n);
    Console.WriteLine($"numeros de Giuga ate {n:N0} pelo crivo ({t.Elapsed.TotalSeconds:F1} s)");
    foreach (var (ate, quantos) in Medidas.PorDecada(n))
        Console.WriteLine($"   ate {ate,16:N0}: {quantos}");
    Console.WriteLine("os numeros, fatorados por divisao, e a soma de 1/p menos 1/n:");
    foreach (var x in lista)
    {
        var l = Medidas.Analisa(x);
        Console.WriteLine($"   {x,16:N0} = {string.Join(" x ", l.Primos)}   ({l.Primos.Count} primos)   soma = {l.SomaNum}/{l.SomaDen}");
    }
    var oeis = Juiz.Oeis.Where(x => x <= n).ToList();
    bool bate = lista.Select(x => (BigInteger)x).SequenceEqual(oeis);
    if (!bate) falhas++;
    Console.WriteLine($"contra A007850 ate {n:N0}: {(bate ? "bate termo a termo" : "NAO BATE")}");
}

void JuizContraCrivo()
{
    var t = Stopwatch.StartNew();
    var (c, d, s) = Medidas.Conferir(1_000_000, 3_000);
    Console.WriteLine($"crivo ate 1.000.000: {string.Join(", ", c)}");
    Console.WriteLine($"definicao (fatorando todo n) ate 1.000.000: {string.Join(", ", d)}");
    Console.WriteLine($"soma de Sondow ate 3.000: {string.Join(", ", s)}");
    bool bate = c.SequenceEqual(d) && s.SequenceEqual(c.Where(x => x <= 3_000));
    if (!bate) falhas++;
    Console.WriteLine($"os tres concordam: {(bate ? "sim" : "NAO")} ({t.Elapsed.TotalSeconds:F1} s)");
}

void DaOeis()
{
    var t = Stopwatch.StartNew();
    Console.WriteLine("os termos da OEIS que cabem em 64 bits, fatorados por divisao:");
    foreach (var x in Juiz.Oeis.Where(x => x < ulong.MaxValue))
    {
        var l = Medidas.Analisa((ulong)x);
        bool def = Juiz.PelaDefinicao((ulong)x);
        if (!def) falhas++;
        Console.WriteLine($"   {x,26:N0} = {string.Join(" x ", l.Primos)}   soma = {l.SomaNum}/{l.SomaDen}   definicao: {(def ? "sim" : "NAO")}");
    }
    Console.WriteLine($"({t.Elapsed.TotalSeconds:F1} s)");
}
