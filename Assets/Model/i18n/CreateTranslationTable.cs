#if UNITY_EDITOR
using System;
using System.IO;
using System.Text;
using UnityAtoms.BaseAtoms;
using UnityEditor;
using UnityEngine;

public static class CreateTranslationTable
{
    [MenuItem("Tools/Create Translation Table")]
    public static void Create()
    {
        const string translationsFolder = "Assets/Model/i18n/Translations";
        var guids = AssetDatabase.FindAssets("t:StringConstant", new[]
        {
            translationsFolder
        });
        var tsv = new StringBuilder();
        tsv.AppendLine("Key\tEN\tTranslation");
        foreach (var guid in guids)
        {
            const string end = "EN.asset";
            var path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(end)) continue;
            var asset = AssetDatabase.LoadAssetAtPath<StringConstant>(path);
            var filename = Path.GetFileName(path);
            var name = filename[..filename.LastIndexOf(end, StringComparison.Ordinal)];
            tsv.Append(name);
            tsv.Append('\t');
            tsv.Append(asset.Value);
            tsv.Append("\t\n");
        }

        var destination = Path.Join(Path.GetFullPath(translationsFolder), "translations.tsv");
        File.WriteAllText(destination, tsv.ToString());
        
        Debug.Log($"Translation table created at {destination}");
    }
}
#endif