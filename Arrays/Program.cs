//Question: Can we use foreach in multi-dimensional Arrays instead of using regular for iteration to loop the items
//2D array declaration
//int[,] matrix = new int[2, 3];
//It treats the 2D array as a flattened sequence internally.
int[,] matrix = new int[3, 3]
{
    { 1, 2, 3 },
    { 4, 5, 6 },
    { 7, 8, 9 }
};

// Visual Representation
//         Column →
//         0   1   2
// Row ↓
// 0      [1] [2] [3]
// 1      [4] [5] [6]
// 2      [7] [8] [9]

// foreach(int value in matrix)
// {
//     Console.WriteLine(value);
// }

// Console.WriteLine(matrix.GetLength(0));

// for(int i = 0; i < matrix.GetLength(0); i++)
// {
//     for(int j = 0; j < matrix.GetLength(1); j++)
//     {
//         Console.WriteLine(matrix[i,j]);
//     }
// }

// matrix.GetLength(0) --> Number of rows
// matrix.GetLength(1) --> Number of columns