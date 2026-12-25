#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Review2.Editor
{
    public class GaussianPLYAnalyzerWindow : EditorWindow
    {
        string _path;
        string _summary = "Choose a binary PLY produced by a 3DGS pipeline.";

        [MenuItem("Tools/Review 2/Analyze Gaussian PLY")]
        public static void Open() => GetWindow<GaussianPLYAnalyzerWindow>("Gaussian PLY Analyzer");

        void OnGUI()
        {
            GUILayout.Label("Gaussian / PLY Payload Analyzer", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "This is an analysis tool, not the renderer. It reports the vertex count and estimated storage reduction when 32-bit float attributes are packed as 16-bit values. Use this as implementation evidence for the memory-efficiency module.",
                MessageType.Info);

            if (GUILayout.Button("Select PLY"))
            {
                _path = EditorUtility.OpenFilePanel("Select 3DGS PLY", "", "ply");
                if (!string.IsNullOrEmpty(_path)) Analyze(_path);
            }

            EditorGUILayout.TextArea(_summary, GUILayout.MinHeight(180));
        }

        void Analyze(string path)
        {
            try
            {
                using var fs = File.OpenRead(path);
                using var br = new StreamReader(fs);
                string line;
                int vertices = 0;
                bool header = true;
                int floatProps = 0;
                int propCount = 0;
                List<string> props = new List<string>();

                while (header && (line = br.ReadLine()) != null)
                {
                    string[] parts = line.Trim().Split(' ');
                    if (parts.Length == 3 && parts[0] == "element" && parts[1] == "vertex")
                        int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out vertices);

                    if (parts.Length >= 3 && parts[0] == "property" && parts[1] != "list")
                    {
                        propCount++;
                        props.Add(parts[2]);
                        if (parts[1] == "float" || parts[1] == "float32" || parts[1] == "double" || parts[1] == "float64")
                            floatProps++;
                    }

                    if (line.Trim() == "end_header") header = false;
                }

                long fileBytes = new FileInfo(path).Length;
                long estimatedFloat32 = (long)vertices * floatProps * 4L;
                long estimatedFP16 = (long)vertices * floatProps * 2L;
                double reduction = estimatedFloat32 > 0 ? 100.0 * (1.0 - (double)estimatedFP16 / estimatedFloat32) : 0.0;

                _summary =
                    $"File: {Path.GetFileName(path)}\n" +
                    $"File size: {fileBytes / (1024.0 * 1024.0):0.00} MB\n" +
                    $"Gaussian/vertex records: {vertices:N0}\n" +
                    $"Numeric properties in header: {propCount}\n" +
                    $"Float/double properties: {floatProps}\n" +
                    $"Estimated attribute payload @ FP32: {estimatedFloat32 / (1024.0 * 1024.0):0.00} MB\n" +
                    $"Estimated same attributes @ FP16: {estimatedFP16 / (1024.0 * 1024.0):0.00} MB\n" +
                    $"Theoretical reduction for those attributes: {reduction:0.0}%\n\n" +
                    "Header properties:\n- " + string.Join("\n- ", props);
            }
            catch (Exception e)
            {
                _summary = "Analysis failed: " + e.Message;
            }
        }
    }
}
#endif
