// 問題の Solve を、入力例ファイル or 本物の標準入力で実行する
public static class Runner
{
    public static void Run(Action solve)
    {
        string name = solve.Method.DeclaringType!.Name;

        // `--stdin` を付けたときは本物の標準入力から読む
        //   手入力:   dotnet run --project src/Practice -- --stdin   （入力後 Ctrl+Z → Enter）
        //   ファイル: Get-Content data.txt | dotnet run --project src/Practice -- --stdin
        if (Environment.GetCommandLineArgs().Contains("--stdin"))
        {
            solve();
            return;
        }

        // それ以外は Inputs/<問題名>/*.txt をすべて順番に試す
        string dir = Path.Combine(AppContext.BaseDirectory, "Inputs", name);
        string[] files = Directory.Exists(dir)
            ? Directory.GetFiles(dir, "*.txt").OrderBy(f => f, StringComparer.Ordinal).ToArray()
            : [];

        if (files.Length == 0)
        {
            Console.WriteLine($"Inputs/{name}/ に入力例(.txt)がありません。標準入力から読みます。");
            solve();
            return;
        }

        TextReader originalIn = Console.In;
        TextWriter originalOut = Console.Out;

        foreach (string file in files)
        {
            string caseName = Path.GetFileNameWithoutExtension(file);
            originalOut.WriteLine($"===== {name} / {caseName} =====");

            var output = new StringWriter();
            Console.SetIn(new StringReader(File.ReadAllText(file)));
            Console.SetOut(output);
            try
            {
                solve();
            }
            catch (Exception e)
            {
                Console.SetOut(originalOut);
                originalOut.Write(output);
                originalOut.WriteLine($"[例外] {e}");
                continue;
            }
            finally
            {
                Console.SetIn(originalIn);
                Console.SetOut(originalOut);
            }

            string actual = output.ToString();
            originalOut.Write(actual);

            // 期待する出力ファイル (1.out など) があれば比較する
            string expectedFile = Path.ChangeExtension(file, ".out");
            if (File.Exists(expectedFile))
            {
                bool ok = Normalize(File.ReadAllText(expectedFile)) == Normalize(actual);
                originalOut.WriteLine(ok ? "→ OK" : $"→ NG（期待値）\n{File.ReadAllText(expectedFile).TrimEnd()}");
            }
        }
    }

    // 改行コードや末尾の空白の違いは無視する
    static string Normalize(string s) =>
        string.Join("\n", s.Replace("\r\n", "\n").TrimEnd().Split('\n').Select(l => l.TrimEnd()));
}
