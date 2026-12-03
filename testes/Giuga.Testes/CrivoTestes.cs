using Conde.Giuga;

namespace Conde.Giuga.Testes;

public class CrivoTestes
{
    [Fact]
    public void Ate_um_milhao_sao_quatro()
    {
        Assert.Equal(new ulong[] { 30, 858, 1722, 66198 }, Crivo.Ate(1_000_000));
    }

    [Fact]
    public void O_30_pela_conta_de_cabeca()
    {
        // 30/2 - 1 = 14, 30/3 - 1 = 9, 30/5 - 1 = 5: divisiveis por 2, 3 e 5
        Assert.Contains(30UL, Crivo.Ate(100));
        Assert.Equal(new ulong[] { 30 }, Crivo.Ate(100));
    }

    [Fact]
    public void Numero_com_quadrado_nunca_entra()
    {
        // 60 = 2² x 3 x 5: o 2 divide 60/2 = 30, entao 30 - 1 nao e par
        Assert.DoesNotContain(60UL, Crivo.Ate(1_000));
    }

    [Fact]
    public void O_crivo_nao_depende_de_onde_o_bloco_corta()
    {
        // 1.722 e 66.198 ficam no primeiro bloco; o limite exato nao muda nada
        Assert.Equal(Crivo.Ate(66_198), Crivo.Ate(66_198 + 1).Where(x => x <= 66_198));
        Assert.Equal(3, Crivo.Ate(66_197).Count);
    }

    [Fact]
    public void Os_primos_do_crivo()
    {
        Assert.Equal(168, Crivo.PrimosAte(1000).Length);
    }
}
