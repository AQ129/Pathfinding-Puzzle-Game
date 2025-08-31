// Assets/Script/RunPython.cs
using UnityEngine;
using System.Diagnostics;
using System.IO;

public class RunPython : MonoBehaviour
{
    [SerializeField] string pythonExe = "python";                 
    [SerializeField] string scriptPath = "Assets/Script/test.py";

    void Awake()
    {
        CallGen(
        index: 0, width: 8, height: 8,
        pathWidth: 4, numEnemies: 0, enemySpeed: 0, numTurns: 2,
        label: "Tutorial"
    );

        // 1–3) Easy
        CallGen(
            index: 1, width: 12, height: 10,
            pathWidth: 3, numEnemies: 1, enemySpeed: 1, numTurns: 3,
            label: "Easy1"
        );
        CallGen(
            index: 2, width: 13, height: 11,
            pathWidth: 3, numEnemies: 2, enemySpeed: 1, numTurns: 4,
            label: "Easy2"
        );
        CallGen(
            index: 3, width: 14, height: 12,
            pathWidth: 2, numEnemies: 2, enemySpeed: 1, numTurns: 4,
            label: "Easy3"
        );

        // 4–6) Medium
        CallGen(
            index: 4, width: 15, height: 12,
            pathWidth: 2, numEnemies: 3, enemySpeed: 2, numTurns: 5,
            label: "Medium1"
        );
        CallGen(
            index: 5, width: 16, height: 13,
            pathWidth: 2, numEnemies: 3, enemySpeed: 2, numTurns: 6,
            label: "Medium2"
        );
        CallGen(
            index: 6, width: 17, height: 13,
            pathWidth: 2, numEnemies: 4, enemySpeed: 2, numTurns: 6,
            label: "Medium3"
        );

        // 7–9) Hard
        CallGen(
            index: 7, width: 18, height: 14,
            pathWidth: 1, numEnemies: 4, enemySpeed: 3, numTurns: 8,
            label: "Hard1"
        );
        CallGen(
            index: 8, width: 19, height: 15,
            pathWidth: 1, numEnemies: 5, enemySpeed: 3, numTurns: 9,
            label: "Hard2"
        );
        CallGen(
            index: 9, width: 20, height: 16,
            pathWidth: 1, numEnemies: 5, enemySpeed: 3, numTurns: 10,
            label: "Hard3"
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
