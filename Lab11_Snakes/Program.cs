//Alex Gardner - Lab 11 Snakes - 4/8/26
using Lab11_Snakes;

Board mainBoard = new Board(10, 10, '@');
mainBoard.Draw();


while(mainBoard.Playing)
{
    ConsoleKey key = Console.ReadKey().Key;

    switch(key)
    {
        case ConsoleKey.UpArrow:
            mainBoard.MainSnake.SetDirection(Directions.Up);
            break;
        case ConsoleKey.DownArrow:
            mainBoard.MainSnake.SetDirection(Directions.Down);
            break;
        case ConsoleKey.LeftArrow:
            mainBoard.MainSnake.SetDirection(Directions.Left);
            break;
        case ConsoleKey.RightArrow:
            mainBoard.MainSnake.SetDirection(Directions.Right);
            break;
    }

    mainBoard.MainSnake.Move();

    mainBoard.Draw();
}
