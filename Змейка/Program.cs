class masiv
{
    static void Main(String[] args)
    {


        int Верхняя = 0;
        int Нижняя = 5;
        int Левая = 0;
        int Правая = 5;
        int count = 0;
        int n = 6;
        int k = 6;
        int[,] t = new int[n, k];
        for (int i = Левая; i < t.GetLength(0) - 1; i++)
        {
            ++count;
            t[Верхняя, i] = count;
            Console.WriteLine($"1){Верхняя},{i}: {count}");

        }
        for (int j = Верхняя; j < Нижняя + 1; j++)
        {
            ++count;
            t[j, 5] = count;
            Console.WriteLine($"2){j},{5}: {count}");
        }
        for (int i = 4; i > Левая - 1; i--)
        {
            ++count;
            t[5, i] = count;
            Console.WriteLine($"3){5},{i}: {count}");
        }
        for (int i = Нижняя - 1; i > 0; i--)
        {
            ++count;
            t[i, 0] = count;
            Console.WriteLine($"4){i},{0}: {count}");
        }
        for (int j = 1; j < 5; j++)
        {
            ++count;
            t[1, j] = count;
            Console.WriteLine($"5){1},{j}: {count}");
        }
        for (int i = 2; i < 5; i++)
        {
            ++count;
            t[i, 4] = count;
            Console.WriteLine($"6){i},{4}: {count}");
        }
        for (int j = 3; j > 0; j--)
        {
            ++count;
            t[4, j] = count;
            Console.WriteLine($"8){4},{j}: {count}");
        }
       
        for (int i = 3; i > 1; i--)
        {
            ++count;
            t[i, 1] = count;
            Console.WriteLine($"9){i},{1}: {count}");
        }
        for (int j = 2; j < 4; j++)
        {
            ++count;
            t[2, j] = count;
            Console.WriteLine($"10){2},{j}: {count}");
        }
        for (int j = 3; j > 1; j--)
        {
            ++count;
            t[3, j] = count;
            Console.WriteLine($"11){3},{j}: {count}");
        }
        
        Print(t);
   
    }
    static void Print(int[,] arg)
    {
        for (int i = 0; i < arg.GetLength(0); i++)
        {
            for (int j = 0; j < arg.GetLength(1); j++)
            {
                
                Console.Write($"{ arg[i, j],3}  | ");
                
            }
            Console.WriteLine();
        }
        


    }
    //ЧТО ТО 
}

