// Assets/Script/RunPython.cs
using UnityEngine;
using System.Diagnostics;
using System.IO;

public class RunPython : MonoBehaviour
{
    [SerializeField] string pythonExe = "python";                 // đường dẫn python (nếu cần, set full path)
    [SerializeField] string scriptPath = "Assets/Script/test.py"; // script python ở trên

    void Awake()
    {
        // 0) Tutorial: nhỏ, path rộng, 0 enemy, ít turn
        CallGen(
            index: 0, width: 8,  height: 8,
            pathWidth: 4, numEnemies: 0, enemySpeed: 0, numTurns: 2,
            label: "Tutorial"
        );

        // 1) Easy: to hơn, path 3, enemy ít & chậm, turn 3
        CallGen(
            index: 1, width: 12, height: 10,
            pathWidth: 3, numEnemies: 2, enemySpeed: 1, numTurns: 3,
            label: "Easy"
        );

        // 2) Medium: to hơn, path 2, enemy vừa, turn 5
        CallGen(
            index: 2, width: 15, height: 12,
            pathWidth: 2, numEnemies: 4, enemySpeed: 2, numTurns: 5,
            label: "Medium"
        );

        // 3) Hard: lớn, path 1, enemy nhiều & nhanh, turn 8
        CallGen(
            index: 3, width: 18, height: 14,
            pathWidth: 1, numEnemies: 6, enemySpeed: 3, numTurns: 8,
            label: "Hard"
        );
    }

    void CallGen(int index, int width, int height, int pathWidth, int numEnemies, int enemySpeed, int numTurns, string label)
    {
        string fullScript = Path.GetFullPath(scriptPath);

        string args =
            $"\"{fullScript}\" " +
            $"--index {index} " +
            $"--width {width} --height {height} " +
            $"--path_width {pathWidth} " +
            $"--num_enemies {numEnemies} --enemy_speed {enemySpeed} " +
            $"--num_turns {numTurns} " +
            $"--label \"{label}\"";

        var psi = new ProcessStartInfo
        {
            FileName = pythonExe,
            Arguments = args,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        using (var p = Process.Start(psi))
        {
            string stdout = p.StandardOutput.ReadToEnd();
            string stderr = p.StandardError.ReadToEnd();
            p.WaitForExit();

            if (!string.IsNullOrEmpty(stdout)) UnityEngine.Debug.Log($"[Py OUT] {stdout}");
            if (!string.IsNullOrEmpty(stderr)) UnityEngine.Debug.LogError($"[Py ERR] {stderr}");
        }
    }
}
