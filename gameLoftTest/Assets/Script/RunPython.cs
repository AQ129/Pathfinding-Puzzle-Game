using UnityEngine;
using System.Diagnostics;
using System.IO;

public class LevelGenerator : MonoBehaviour
{
    void Awake()
    {
        // chạy python với tham số: width=15, height=10, difficulty="Easy"
        RunPythonScript("Assets/Script/test.py", "10 10 Easy");
    }

    void RunPythonScript(string scriptPath, string args = "")
    {
        string fullPath = Path.GetFullPath(scriptPath);

        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = "python",
            Arguments = $"\"{fullPath}\" {args}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using (Process process = Process.Start(psi))
        {
            string output = process.StandardOutput.ReadToEnd();
            string errors = process.StandardError.ReadToEnd();
            process.WaitForExit();

            //UnityEngine.Debug.Log("Python output:\n" + output);
            if (!string.IsNullOrEmpty(errors))
                UnityEngine.Debug.LogError("Python errors:\n" + errors);
        }
    }
}
