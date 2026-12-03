using System.Numerics;
using Conde.Giuga;

namespace Conde.Giuga.Testes;

/// <summary>Minutos: rodam so no job 'pesado' do CI.</summary>
[Trait("Category", "Pesado")]
public class PesadoTestes
{
    [Fact]
    public void Ate_dois_e_meio_por_10_a_10_sao_os_seis_primeiros_da_OEIS()
    {
        var lista = Crivo.Ate(25_000_000_000);
        Assert.Equal(new ulong[] { 30, 858, 1722, 66198, 2_214_408_306, 24_423_128_562 }, lista);
        Assert.Equal(Juiz.Oeis.Take(6), lista.Select(x => (BigInteger)x));
    }

    [Fact]
    public void A_definicao_ate_um_milhao_e_Sondow_ate_tres_mil()
    {
        var (crivo, definicao, sondow) = Medidas.Conferir(1_000_000, 3_000);
        Assert.Equal(crivo, definicao);
        Assert.Equal(crivo.Where(x => x <= 3_000), sondow);
    }
}
