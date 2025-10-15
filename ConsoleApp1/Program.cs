// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
public class Solution
{

    //回傳值 int 1 or2 or 0 輸入 x y z
    public int FindClosest(int x, int y, int z)
    {
        //1. 輸入
        //先算x與y到z的距離
        int dX = x - z;
        int dY = y - z;

        //2. 處理
        //距離的絕對值
        if (dX < 0) dX = -dX;

        if (dY < 0) dY = -dY;

        //3. 輸出
        if (dX < dY)
        {
            return 1;
        }
        else if (dX > dY)
        {
            return 2;
        }
        else
        {
            return 0;
        }
    }
}