// 新しい問題を作るときはこのファイルをコピーして、ファイル名とクラス名を問題名に変える
// 入力例は Inputs/<クラス名>/1.txt, 2.txt ... に置く（期待する出力は 1.out, 2.out ... 任意）
public static class Template
{
    public static void Solve()
    {
        string line = Console.ReadLine() ?? "";
        Console.WriteLine(line);
    }
}
