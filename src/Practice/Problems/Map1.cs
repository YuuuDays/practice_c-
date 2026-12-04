// マップの指定したマスの . と # を入れ替える
public static class Map1
{
    public static void Solve()
    {
        // 1行目：マップの行数（列数は各行の文字列の長さでわかるので使わない）
        int[] size = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
        int h = size[0];

        // 2行目から：マップを1行ずつcharの配列にして読む
        char[][] map = new char[h][];
        for (int y = 0; y < h; y++)
        {
            map[y] = Console.ReadLine()!.ToCharArray();
        }

        // 最後の行：入れ替えるマスの位置
        int[] pos = Console.ReadLine()!.Split(' ').Select(int.Parse).ToArray();
        int py = pos[0];
        int px = pos[1];

        // . なら # に、それ以外なら . にする
        map[py][px] = map[py][px] == '.' ? '#' : '.';

        // 1行ずつ文字列に戻して表示する
        foreach (char[] row in map)
        {
            Console.WriteLine(new string(row));
        }
    }
}
