# numeros-de-giuga

Os números de Giuga em C# (.NET 8), sem dependência nenhuma: todo número até 2,5 x 10^10
por um crivo que não fatora ninguém, conferido pela definição, pela soma de Sondow e pela
lista da OEIS.

## O que é

Um número composto `n` é **de Giuga** quando todo primo `p` que divide `n` divide também
`n/p - 1`. O primeiro é o 30:

```
30 / 2 - 1 = 14   divisível por 2
30 / 3 - 1 =  9   divisível por 3
30 / 5 - 1 =  5   divisível por 5
```

Giuseppe Giuga chegou neles em 1950, tentando provar que um número é primo se e só se
`1^(n-1) + 2^(n-1) + ... + (n-1)^(n-1)` deixa resto -1 na divisão por `n`. Um contraexemplo
teria que ser de Giuga e de Carmichael ao mesmo tempo, e até hoje ninguém achou um.

## Os quatro achados

- **Até 2,5 x 10^10 são seis, e são os seis primeiros da A007850.** 30, 858, 1.722, 66.198,
  2.214.408.306 e 24.423.128.562. Entre 66.198 e 2.214.408.306 não há nenhum: de 10^5 a
  10^9 a contagem fica parada em 4.
- **Nos nove da OEIS que cabem em 64 bits, a soma de 1/p menos 1/n dá exatamente 1.**
  Para `n` sem fator repetido, ser de Giuga é o mesmo que essa soma ser inteira. Fatorando os nove por divisão, ela nunca
  dá 2 ou mais.
- **Os nove começam por 2 x 3, e o terceiro primo é 5, 7 ou 11.** O 5 só no 30; o 7 em
  cinco deles e o 11 em três. A quantidade de primos vai 3, 4, 4, 5, 6, 6, 7, 7, 7.
- **Três juízes que não se falam concordam.** A definição, fatorando todo `n` até 10^6, acha
  os mesmos quatro do crivo. A soma de Sondow (um composto é de Giuga se e só se a soma de
  `i^phi(n)` de 1 até n - 1 deixa resto -1) acha só 30, 858 e 1.722 até 3.000, como o crivo.

## Por década

| até | quantos |
|---|---|
| 100 | 1 |
| 1.000 | 2 |
| 10.000 | 3 |
| 100.000 a 1.000.000.000 | 4 |
| 10.000.000.000 | 5 |
| 25.000.000.000 | 6 |

## Os seis, fatorados

| n | primos | soma de 1/p menos 1/n |
|---|---|---|
| 30 | 2 x 3 x 5 | 1 |
| 858 | 2 x 3 x 11 x 13 | 1 |
| 1.722 | 2 x 3 x 7 x 41 | 1 |
| 66.198 | 2 x 3 x 11 x 17 x 59 | 1 |
| 2.214.408.306 | 2 x 3 x 11 x 23 x 31 x 47057 | 1 |
| 24.423.128.562 | 2 x 3 x 7 x 43 x 3041 x 4447 | 1 |

Os três seguintes da OEIS, fora do alcance do crivo, fatorados por divisão:

```
       432.749.205.173.838 = 2 x 3 x 7 x 59 x 163 x 1381 x 775807
    14.737.133.470.010.574 = 2 x 3 x 7 x 71 x 103 x 67213 x 713863
   550.843.391.309.130.318 = 2 x 3 x 7 x 71 x 103 x 61559 x 29133437
```

## O crivo

`p` divide `n/p - 1` é o mesmo que `n = p (1 + j p)`, ou seja, `n` deixa resto `p` na divisão
por `p²`. Esses são os primos "bons" de `n`, e todo primo bom é menor que a raiz de `n`
(porque `n >= p + p²`).

O crivo anda, para cada primo `p`, de `p²` em `p²` a partir de `p + p²`, e multiplica `p`
no produto dos bons de cada número. No fim, `n` é de Giuga quando o produto dos bons é o
próprio `n`: todo fator primo é bom, e nenhum aparece ao quadrado (se `p²` divide `n`, então
`n/p` é múltiplo de `p` e `n/p - 1` não é). São perto de 0,45 N passos, em blocos de 2^20
números rodando em paralelo. Até 10^10 leva perto de 46 s; até 2,5 x 10^10, pouco mais de
2 minutos.

## O que as medidas me corrigiram

- **Pus 10^10 num passo do CI que roda nos nove jobs da matriz.** Medindo aqui, 10^10 levou
  46 s numa máquina de doze núcleos; nos runners de quatro, vezes nove jobs, seria a maior parte do CI. O
  passo da matriz foi para 10^9 e o 2,5 x 10^10 ficou só no job pesado.

O crivo bateu com a OEIS e com os dois juízes na primeira rodada. Por isso a bateria também
tem casos de cabeça, como o 30 pela conta de cabeça e o 60, que tem quadrado e não pode
entrar.

## Rodar

```bash
dotnet test testes/Giuga.Testes/Giuga.Testes.csproj -c Release --filter "Category!=Pesado"
dotnet test testes/Giuga.Testes/Giuga.Testes.csproj -c Release --filter "Category=Pesado"
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- decadas 1000000000
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- juiz
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- oeis
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- tudo   # 2,5 x 10^10
```

## Mapa

| arquivo | o que faz |
|---|---|
| `src/Giuga/Crivo.cs` | o crivo dos primos bons, em blocos paralelos |
| `src/Giuga/Juiz.cs` | a definição por divisão, a soma de Sondow, a soma de 1/p, a OEIS |
| `src/Giuga/Medidas.cs` | décadas, a análise de cada número, a conferência |
| `ferramentas/Medidor` | imprime as tabelas deste README |
| `testes/Giuga.Testes/MedidasTestes.cs` | os números acima, presos |

24 testes (22 na bateria rápida e 2 pesados). MIT.
