# Vaso em realidade aumentada

Protótipo de Engenharia de Software para testar como um objeto decorativo fica em um ambiente real. O projeto permite experimentar a posição e o tamanho de um vaso virtual antes de escolher onde colocá-lo.

## Como foi feito

- Importei para o Unity 6.6 um modelo FBX de uma suculenta com suas texturas.
- Usei um script C# no Editor do Unity e o Unity USD Toolkit para exportar o protótipo em USDZ.
- Abri o modelo no iPhone com o AR Quick Look e testei seu posicionamento em duas superfícies.

## O que observei

Na mesa de jantar, o vaso pareceu pequeno em relação ao tampo. Na mesa menor, perto da janela, ficou mais proporcional. Durante o teste, arrastei o vaso de volta para o tampo e ajustei seu tamanho com gestos na tela.

## Crédito do modelo 3D

[Potted Plant 04](https://polyhaven.com/a/potted_plant_04), de James Ray Cock, disponibilizado pela Poly Haven sob CC0.

## Como testar

Abra `VasoAR.usdz` no app Arquivos do iPhone e selecione **RA** para posicionar o vaso em uma superfície. Arraste para mudar a posição e use um gesto de pinça para ajustar o tamanho.

## Como usar o script no Unity

O arquivo `ExportarCaixaAR.cs` é um script de Editor. Para reutilizá-lo, instale o [Unity USD Toolkit](https://github.com/Unity-Technologies/com.unity.usd-toolkit) e copie o script para `Assets/Editor` em um projeto Unity. Importe o FBX e habilite **Read/Write Enabled** nas configurações de importação. Na **Hierarchy**, coloque o vaso sob um objeto pai chamado `Caixa AR`. Selecione o pai e execute **Tools → Exportar Caixa AR**. Salve a exportação como `VasoAR.usdz`.
