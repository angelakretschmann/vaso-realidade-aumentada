using Unity.USDToolkit;
using UnityEditor;
using UnityEngine;

public static class ExportarCaixaAR
{
    [MenuItem("Tools/Exportar Caixa AR")]
    private static void Exportar()
    {
        var caixa = Selection.activeGameObject;
        if (caixa == null || caixa.name != "Caixa AR")
        {
            EditorUtility.DisplayDialog("Exportar Caixa AR",
                "Selecione o objeto pai Caixa AR na Hierarchy.", "OK");
            return;
        }

        var caminho = EditorUtility.SaveFilePanel(
            "Exportar Caixa AR", "", "CaixaAR", "usdz");
        if (string.IsNullOrEmpty(caminho))
            return;

        var resultado = UsdExporter.ExportGameObjectWithResult(
            caixa, caminho, new UsdExportOptions
            {
                RootPrimName = "CaixaAR",
                MetersPerUnit = 1f,
                TransformPolicy = UsdTransformPolicy.BakedMesh,
                ExportTextures = true 
            });
        Debug.Log(resultado.ToString());
    }
}

