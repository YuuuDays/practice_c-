public static class Map2
{
    public static void Solve()
    {
        // var input = Console.ReadLine() ?? throw new InvalidOperationException();
        // var x = int.Parse(input.Split(' ')[0]);
        // var y = int.Parse(input.Split(' ')[1]);

        // リファクタリング
        var input = Console.ReadLine()!
                        .Split(' ')
                        .Select(int.Parse)
                        .ToArray();
        var x = input[0];
        var y = input[1];
        
        string[,] jug = new string[x, y];

        for(int i = 0; i < x; i++)
        {
            var line = Console.ReadLine() ?? throw new InvalidOperationException();
            for (int j = 0; j < y; j++)
            {
                jug[i, j] = line[j].ToString();
            }
        }

        // 入れ替え処理
        var anotherInput = Console.ReadLine()!
                        .Split(' ')
                        .Select(int.Parse)
                        .ToArray();

        var anotherX = anotherInput[0];
        var anotherY = anotherInput[1];

        // まずは対象のものだけ
        ReplaceString(jug, anotherX, anotherY);

        // 上下左右の座標を定義
        int[] dy = {-1, 0, 1, 0};
        int[] dx = {0, 1, 0, -1};

        // 入れ替え処理
        for(int i = 0; i < 4; i++)
        {
            int newX = anotherX + dx[i];
            int newY = anotherY + dy[i];

            // 範囲外の座標はスキップ
            if(newX < 0 || newX >= x || newY < 0 || newY >= y)
            {
                continue;
            }

            // 文字列の置き換え作業
            ReplaceString(jug, newX, newY);
        }

        //　結果の表示
        for(int i = 0; i < x; i++)
        {
            for(int j = 0; j < y; j++)
            {
                Console.Write(jug[i, j]);
            }
            Console.WriteLine();
        }
    }
        // ここで文字列の置き換え作業する関数
        public static string[,] ReplaceString(string[,] jug, int x, int y)
        {
            if(jug[x, y] == ".")
            {
                jug[x, y] = "#";
            }
            else
            {
                jug[x, y] = ".";
            }
            return jug;
        }
    
}