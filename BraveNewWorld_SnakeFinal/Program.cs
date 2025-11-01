using System;
using System.Collections.Generic;
using System.IO;

namespace Snake
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "map.txt");

            char[,] map = ReadMap(filePath);

            Random random = new Random();

            int[,] snakeSegmentsPositions = GetStartPosition(map, random);
            int[] direction = new int[] { snakeSegmentsPositions[0, 0], snakeSegmentsPositions[0, 1] };

            ConsoleKeyInfo pressedKey = new ConsoleKeyInfo('y', ConsoleKey.Y, false, false, false);

            int enlargerSignsAmount = 15;
            int reducerSignsAmount = 15;

            HashSet<(int, int)> usedCoordinates = GetWallCoordinates(map);
            HashSet<(int, int)> lengthIncrementsCoordinates = SetUniqueCoordinates(ref usedCoordinates, direction, enlargerSignsAmount, map, random);
            HashSet<(int, int)> lengthDecrementsCoordinates = SetUniqueCoordinates(ref usedCoordinates, direction, reducerSignsAmount, map, random);

            Console.WindowWidth = 120;
            Console.WindowHeight = 60;
            Console.CursorVisible = false;

            bool isWork;

            do
            {
                bool isLengthDecrementEaten = false;
                bool isLengthIncrementEaten = false;

                Renderer(map, snakeSegmentsPositions, lengthIncrementsCoordinates, lengthDecrementsCoordinates);
                ShowInfo(pressedKey, direction, snakeSegmentsPositions, lengthIncrementsCoordinates, lengthDecrementsCoordinates);
                pressedKey = Console.ReadKey();

                direction = GetDirection(pressedKey, snakeSegmentsPositions);
                isWork = HandleDirection(lengthIncrementsCoordinates, lengthDecrementsCoordinates, usedCoordinates, direction, ref snakeSegmentsPositions, map, ref isLengthDecrementEaten, ref isLengthIncrementEaten, out bool isNotWallDirection, out bool isNotSelfDirection);
                snakeSegmentsPositions = GetNextPositions(snakeSegmentsPositions, direction, isLengthDecrementEaten, isLengthIncrementEaten);

                Console.Clear();
            } while (isWork);

            Console.WriteLine("Нажмите любую клавишу");

            Console.ReadKey();
        }

        static char[,] ReadMap(string filePath)
        {
            string[] file = File.ReadAllLines(filePath);
            char[,] map = new char[GetMaxLengthOfLine(file), file.Length];

            for (int x = 0; x < map.GetLength(0); x++)
                for (int y = 0; y < map.GetLength(1); y++)
                    map[x, y] = file[y][x];

            return map;
        }

        static int GetMaxLengthOfLine(string[] lines)
        {
            int maxLength = lines[0].Length;

            for (int i = 0; i < lines.Length; i++)
                if (lines[i].Length > maxLength)
                    maxLength = lines[i].Length;

            return maxLength;
        }

        static int[,] EnlargeLength(int[,] segmentsPositions, int[] direction)
        {
            int newLength = segmentsPositions.GetLength(0) + 1;
            int[,] newCoordinates = new int[newLength, 2];

            for (int i = 0; i < segmentsPositions.GetLength(0); i++)
            {
                newCoordinates[i, 0] = segmentsPositions[i, 0];
                newCoordinates[i, 1] = segmentsPositions[i, 1];
            }

            newCoordinates[newLength - 1, 0] = direction[0];
            newCoordinates[newLength - 1, 1] = direction[1];

            return newCoordinates;
        }

        static int[,] ReduceLength(int[,] segmentsPositions, int[] direction)
        {
            int newLength = segmentsPositions.GetLength(0) - 1;
            int[,] newCoordinates = new int[newLength, 2];

            for (int i = 0; i < newLength - 1; i++)
            {
                newCoordinates[i, 0] = segmentsPositions[i + 2, 0];
                newCoordinates[i, 1] = segmentsPositions[i + 2, 1];
            }

            newCoordinates[newLength - 1, 0] = direction[0];
            newCoordinates[newLength - 1, 1] = direction[1];

            return newCoordinates;
        }

        static bool ConfirmNoSelfCrossing(int[] direction, int[,] segmentsPositions)
        {
            int matchesAmount = 0;
            int fullMatch = 2;

            for (int i = 0; i < segmentsPositions.GetLength(0) - 1; i++)
            {
                for (int j = 0; j < segmentsPositions.GetLength(1); j++)
                {
                    if (segmentsPositions[i, j] == direction[j])
                    {
                        matchesAmount++;
                    }
                }

                if (matchesAmount == fullMatch)
                    return false;
                else
                    matchesAmount = 0;
            }

            return true;
        }

        static int[] GetDirection(ConsoleKeyInfo pressedKey, int[,] segmentsPositions)
        {
            int lastElement = segmentsPositions.GetLength(0) - 1;
            int nextPositionX = segmentsPositions[lastElement, 0];
            int nextPositionY = segmentsPositions[lastElement, 1];

            ConsoleKey moveUp = ConsoleKey.UpArrow;
            ConsoleKey moveDown = ConsoleKey.DownArrow;
            ConsoleKey moveLeft = ConsoleKey.LeftArrow;
            ConsoleKey moveRight = ConsoleKey.RightArrow;

            if (pressedKey.Key == moveUp)
                nextPositionY--;
            if (pressedKey.Key == moveDown)
                nextPositionY++;
            if (pressedKey.Key == moveLeft)
                nextPositionX--;
            if (pressedKey.Key == moveRight)
                nextPositionX++;

            int[] direction = new int[] { nextPositionX, nextPositionY };

            return direction;
        }

        static int[,] GetNextPositions(int[,] segmentsPositions, int[] direction, bool isLengthDecrementEaten, bool isLengthIncrementEaten)
        {
            if (isLengthDecrementEaten)
            {
                segmentsPositions = ReduceLength(segmentsPositions, direction);
                return segmentsPositions;
            }

            if (isLengthIncrementEaten)
            {
                segmentsPositions = EnlargeLength(segmentsPositions, direction);
                return segmentsPositions;
            }

            int length = segmentsPositions.GetLength(0);
            int[,] newPositions = new int[length, 2];

            if (length > 1)
            {
                for (int i = 0; i < length - 1; i++)
                {
                    newPositions[i, 0] = segmentsPositions[i + 1, 0];
                    newPositions[i, 1] = segmentsPositions[i + 1, 1];
                }
            }

            newPositions[length - 1, 0] = direction[0];
            newPositions[length - 1, 1] = direction[1];

            return newPositions;
        }

        static bool HandleDirection(HashSet<(int, int)> lengthIncrementsCoordinates, HashSet<(int, int)> lengthDecrementsCoordinates, HashSet<(int, int)> usedCoordinates, int[] direction, ref int[,] segmentsPositions, char[,] map, ref bool isLengthDecrementEaten, ref bool isLengthIncrementEaten, out bool isNotWallDirection, out bool isNotSelfDirection)
        {
            char wall = '#';
            isNotWallDirection = map[direction[0], direction[1]] != wall;
            isNotSelfDirection = true;
            HashSet<(int, int)> disjointCoordinates = new HashSet<(int, int)>();

            foreach ((int, int) coordination in usedCoordinates)
                disjointCoordinates.Add(coordination);

            if (segmentsPositions.GetLength(0) > 1)
                isNotSelfDirection = ConfirmNoSelfCrossing(direction, segmentsPositions);

            bool isCanMove = isNotWallDirection && isNotSelfDirection;

            if (isCanMove)
            {
                HashSet<(int, int)> hashOfDirection = new HashSet<(int, int)> { (direction[0], direction[1]) };

                isLengthDecrementEaten = CompareCoordinates(ref lengthDecrementsCoordinates, ref usedCoordinates, hashOfDirection);

                if (isLengthDecrementEaten)
                {
                    bool isLastElementLost = segmentsPositions.GetLength(0) == 1 && isLengthDecrementEaten;

                    if (isLastElementLost)
                        return false;
                }

                isLengthIncrementEaten = CompareCoordinates(ref lengthIncrementsCoordinates, ref usedCoordinates, hashOfDirection);
                bool isAllLengthIncrementsEaten = lengthIncrementsCoordinates.Count == 0;

                if (isAllLengthIncrementsEaten)
                    SetNextLevel();
            }
            else
            {
                int snakeHeadPositionX = segmentsPositions[0, 0];
                int snakeHeadPositionY = segmentsPositions[0, 1];

                (int, int) leftSide = (snakeHeadPositionX, snakeHeadPositionY--);
                (int, int) rightSide = (snakeHeadPositionX, snakeHeadPositionY++);
                (int, int) upSide = (snakeHeadPositionX++, snakeHeadPositionY);
                (int, int) downSide = (snakeHeadPositionX--, snakeHeadPositionY);

                HashSet<(int, int)> potentialMovesCoordinates = new HashSet<(int, int)>() { leftSide, rightSide, upSide, downSide };

                for (int i = 0; i < segmentsPositions.Length; i++)
                    disjointCoordinates.Add((segmentsPositions[i, 0], segmentsPositions[i, 1]));

                bool isHitDeadEnd = CheckDeadEnd(potentialMovesCoordinates, disjointCoordinates);

                if (isHitDeadEnd)
                    return false;
            }

            return true;
        }

        static void SetNextLevel()
        {
            Console.Clear();
            Console.WriteLine("You're WIN\nNext level is in development.");
        }

        static bool CompareCoordinates(ref HashSet<(int, int)> signsCoordinates, ref HashSet<(int, int)> usedCoordinates, HashSet<(int, int)> hashOfDirection)
        {
            foreach ((int, int) coordinate in signsCoordinates)
            {
                if (hashOfDirection.Contains(coordinate))
                {
                    signsCoordinates.Remove(coordinate);
                    usedCoordinates.Remove(coordinate);

                    return true;
                }
            }

            return false;
        }

        static bool CheckDeadEnd(HashSet<(int, int)> nearCoordinates, HashSet<(int, int)> disjointCoordinates)
        {
            foreach ((int, int) coordinate in nearCoordinates)
            {
                if (disjointCoordinates.Contains(coordinate))
                    nearCoordinates.Remove(coordinate);

                if (nearCoordinates.Count == 0)
                    return true;
            }

            return false;
        }

        static int[,] GetStartPosition(char[,] map, Random random)
        {
            int minimumPositionX = 1;
            int minimumPositionY = 1;
            int maximumPositionX = map.GetLength(0) - 1;
            int maximumPositionY = map.GetLength(1) - 1;
            int positionX;
            int positionY;
            char freeSpace = ' ';

            do
            {
                positionX = GetRandomCoordinate(minimumPositionX, maximumPositionX, random);
                positionY = GetRandomCoordinate(minimumPositionY, maximumPositionY, random);
            } while (map[positionX, positionY] != freeSpace);

            int[,] startPosition = new int[,] { { positionX, positionY } };

            return startPosition;
        }

        static int GetRandomCoordinate(int minimumCoordinate, int maximumCoordinate, Random random)
        {
            int randomCoordinate = random.Next(minimumCoordinate, maximumCoordinate);

            return randomCoordinate;
        }

        static HashSet<(int, int)> GetWallCoordinates(char[,] map)
        {
            HashSet<(int, int)> wallCoordinates = new HashSet<(int, int)>();

            for (int y = 0; y < map.GetLength(1); y++)
                for (int x = 0; x < map.GetLength(0); x++)
                    if (map[x, y] == '#')
                        wallCoordinates.Add((x, y));

            return wallCoordinates;
        }

        static HashSet<(int, int)> SetUniqueCoordinates(ref HashSet<(int, int)> usedCoordinates, int[] direction, int coordinatesAmount, char[,] map, Random random)
        {
            int minimumPositionX = 1;
            int minimumPositionY = 1;
            int maximumPositionX = map.GetLength(0) - 1;
            int maximumPositionY = map.GetLength(1) - 1;

            HashSet<(int, int)> uniqueCoordinates = new HashSet<(int, int)>();
            HashSet<(int, int)> directionCoordinates = new HashSet<(int, int)>() { ((direction[0], direction[1])) };

            for (int i = 0; i < coordinatesAmount; i++)
            {
                int positionX;
                int positionY;

                do
                {
                    positionX = GetRandomCoordinate(minimumPositionX, maximumPositionX, random);
                    positionY = GetRandomCoordinate(minimumPositionY, maximumPositionY, random);
                } while (usedCoordinates.Contains((positionX, positionY)) || directionCoordinates.Contains((positionX, positionY)));

                uniqueCoordinates.Add((positionX, positionY));
                usedCoordinates.Add((positionX, positionY));
            }

            return uniqueCoordinates;
        }

        static void Renderer(char[,] map, int[,] segmentsPositions, HashSet<(int, int)> lengthIncrementsCoordinates, HashSet<(int, int)> lengthDecrementsCoordinates)
        {
            DrawWalls(map);
            DrawAllSigns(lengthIncrementsCoordinates, lengthDecrementsCoordinates);
            DrawSnake(segmentsPositions);
        }

        static void DrawWalls(char[,] map)
        {
            for (int y = 0; y < map.GetLength(1); y++)
            {
                for (int x = 0; x < map.GetLength(0); x++)
                {
                    Console.Write(map[x, y]);
                }

                Console.Write("\n");
            }
        }

        static void DrawAllSigns(HashSet<(int, int)> lengthIncrementsCoordinates, HashSet<(int, int)> lengthDecrementsCoordinates)
        {
            char enlargerSign = '+';
            char reducerSign = '-';

            foreach ((int, int) signCoordinate in lengthIncrementsCoordinates)
                DrawSign(signCoordinate, enlargerSign);

            foreach ((int, int) signCoordinate in lengthDecrementsCoordinates)
                DrawSign(signCoordinate, reducerSign);
        }

        static void DrawSign((int, int) signCoordinate, char sign)
        {
            Console.SetCursorPosition(signCoordinate.Item1, signCoordinate.Item2);
            Console.Write(sign);
        }

        static void DrawSnake(int[,] segmentsPositions)
        {
            char snakeSymbol = 'o';
            ConsoleColor headColor = ConsoleColor.Red;
            ConsoleColor bodyColor = ConsoleColor.Green;
            ConsoleColor defaultColor = Console.ForegroundColor;
            Console.ForegroundColor = headColor;
            int snakeHeadPositionX = segmentsPositions[segmentsPositions.GetLength(0) - 1, 0];
            int snakeHeadPositionY = segmentsPositions[segmentsPositions.GetLength(0) - 1, 1];
            Console.SetCursorPosition(snakeHeadPositionX, snakeHeadPositionY);
            Console.Write(snakeSymbol);

            Console.ForegroundColor = defaultColor;

            if (segmentsPositions.GetLength(0) > 1)
            {
                Console.ForegroundColor = bodyColor;

                for (int i = segmentsPositions.GetLength(0) - 2; i >= 0; i--)
                {
                    Console.SetCursorPosition(segmentsPositions[i, 0], segmentsPositions[i, 1]);
                    Console.Write(snakeSymbol);
                }

                Console.ForegroundColor = defaultColor;
            }
        }

        static void ShowInfo(ConsoleKeyInfo pressedKey, int[] direction, int[,] segmentsPositions, HashSet<(int, int)> lengthIncrementsCoordinates, HashSet<(int, int)> lengthDecrementsCoordinates)
        {
            Console.SetCursorPosition(0, 11);
            Console.Write("pressedKey - " + pressedKey.Key + "\n\n" +
                "direction X - " + direction[0] + "\n" +
                "direction Y - " + direction[1] + "\n\n" +
                "elements amount - " + segmentsPositions.GetLength(0) + "\n\n");

            for (int i = 0; i < segmentsPositions.GetLength(0); i++)
            {
                int shiftIndex = 1;
                int nextElement = segmentsPositions.GetLength(0) - i - shiftIndex;
                Console.Write($"element {i + 1} coordinate X - " + segmentsPositions[nextElement, 0] + "\n" +
                              $"element {i + 1} coordinate Y - " + segmentsPositions[nextElement, 1] + "\n\n");
            }

            Console.SetCursorPosition(35, 11);
            Console.Write($"lengthIncrements remained - {lengthIncrementsCoordinates.Count}");
            Console.SetCursorPosition(35, 12);
            Console.Write($"lengthDecrements remained - {lengthDecrementsCoordinates.Count}");
        }
    }
}