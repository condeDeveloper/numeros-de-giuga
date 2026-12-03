using System.Numerics;
using Conde.Giuga;

namespace Conde.Giuga.Testes;

/// <summary>Os numeros do README presos.</summary>
public class MedidasTestes
{
    [Fact]
    public void Ate_um_bilhao_o_crivo_acha_os_cinco_primeiros_da_OEIS()
    {
        var lista = Medidas.Ate(1_000_000_000);
        Assert.Equal(new ulong[] { 30, 858, 1722, 66198 }, lista);
        Assert.Equal(Juiz.Oeis.Where(x => x <= 1_000_000_000), lista.Select(x => (BigInteger)x));
    }

    public static TheoryData<ulong, int> AsDecadas() => new()
    {
        { 100, 1 }, { 1_000, 2 }, { 10_000, 3 }, { 100_000, 4 }, { 1_000_000, 4 },
        { 10_000_000, 4 }, { 100_000_000, 4 }, { 1_000_000_000, 4 },
    };

    [Theory]
    [MemberData(nameof(AsDecadas))]
    public void Por_decada(ulong ate, int quantos)
        => Assert.Equal(quantos, Medidas.PorDecada(1_000_000_000).Single(x => x.ate == ate).quantos);

    // os nove termos da OEIS que cabem em 64 bits
    static IEnumerable<ulong> Nove() => Juiz.Oeis.Where(x => x < ulong.MaxValue).Select(x => (ulong)x);

    [Fact]
    public void Nos_nove_que_cabem_em_64_bits_a_soma_da_exatamente_1()
    {
        Assert.Equal(9, Nove().Count());
        Assert.All(Nove(), n =>
        {
            var l = Medidas.Analisa(n);
            Assert.Equal((BigInteger.One, BigInteger.One), (l.SomaNum, l.SomaDen));
            Assert.True(Juiz.PelaDefinicao(n));
        });
    }

    [Fact]
    public void Todos_comecam_por_2_e_3_e_o_terceiro_primo_e_5_7_ou_11()
    {
        var terceiros = Nove().Select(n => Medidas.Analisa(n).Primos).ToList();
        Assert.All(terceiros, p => Assert.Equal(new ulong[] { 2, 3 }, p.Take(2)));
        Assert.Equal(new ulong[] { 5, 11, 7, 11, 11, 7, 7, 7, 7 }, terceiros.Select(p => p[2]));
        Assert.Equal(new[] { 3, 4, 4, 5, 6, 6, 7, 7, 7 }, terceiros.Select(p => p.Count));
    }

    [Fact]
    public void O_sexto_fatorado()
    {
        Assert.Equal(new ulong[] { 2, 3, 7, 43, 3041, 4447 }, Medidas.Analisa(24_423_128_562).Primos);
    }
}
