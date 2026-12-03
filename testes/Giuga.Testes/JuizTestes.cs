using System.Numerics;
using Conde.Giuga;

namespace Conde.Giuga.Testes;

public class JuizTestes
{
    [Fact]
    public void A_definicao_e_o_crivo_concordam_ate_cem_mil()
    {
        var (crivo, definicao, _) = Medidas.Conferir(100_000, 0);
        Assert.Equal(crivo, definicao);
    }

    [Fact]
    public void A_soma_de_Sondow_acha_os_mesmos_ate_dois_mil()
    {
        var (crivo, _, sondow) = Medidas.Conferir(2_000, 2_000);
        Assert.Equal(new ulong[] { 30, 858, 1722 }, sondow);
        Assert.Equal(crivo, sondow);
    }

    [Fact]
    public void Primo_nao_e_de_Giuga_por_nenhum_dos_dois()
    {
        Assert.False(Juiz.PelaDefinicao(31));
        Assert.False(Juiz.PorSondow(31));
        Assert.Equal(30UL, Juiz.SomaDeSondow(31)); // Fermat: cada i^30 da 1, e sao 30 parcelas
    }

    [Fact]
    public void A_soma_de_1_sobre_p_do_30()
    {
        // 1/2 + 1/3 + 1/5 - 1/30 = 1
        var (num, den) = Juiz.Soma(30, new BigInteger[] { 2, 3, 5 });
        Assert.Equal((BigInteger.One, BigInteger.One), (num, den));
    }

    [Fact]
    public void Fatores_distintos_e_repeticao()
    {
        Assert.Equal(new ulong[] { 2, 3, 5 }, Juiz.Fatores(60).primos);
        Assert.True(Juiz.Fatores(60).repete);
        Assert.False(Juiz.Fatores(30).repete);
    }
}
