
namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
         
            #region Q1
            //int checkNumber = int.Parse(Console.ReadLine());
            //if (checkNumber % 3 == 0 && checkNumber % 4 == 0)
            //    Console.WriteLine("Yes");
            //else
            //    Console.WriteLine("No");
            #endregion

            #region Q2
            //int numberCheck = int.Parse(Console.ReadLine());
            //if (numberCheck < 0)
            //    Console.WriteLine("negative");
            //else
            //    Console.WriteLine("positive");
            #endregion

            #region Q3
            //int firstNum = int.Parse(Console.ReadLine());
            //int secondNum = int.Parse(Console.ReadLine());
            //int thirdNum = int.Parse(Console.ReadLine());

            //int maxNum = Math.Max(firstNum, Math.Max(secondNum, thirdNum));
            //int minNum = Math.Min(firstNum, Math.Min(secondNum, thirdNum));

            //Console.WriteLine("Max element = " + maxNum);
            //Console.WriteLine("Min element = " + minNum);
            #endregion

            #region Q4
            //int checkEvenOdd = int.Parse(Console.ReadLine());
            //if (checkEvenOdd % 2 == 0)
            //    Console.WriteLine("Even");
            //else
            //    Console.WriteLine("Odd");
            #endregion

            #region Q5
            //string input = Console.ReadLine();
            //char charInput = ' ';
            //if (input.Length > 0)
            //    charInput = char.ToLower(input[0]);

            //if (charInput == 'a' || charInput == 'e' || charInput == 'i' || charInput == 'o' || charInput == 'u')
            //    Console.WriteLine("vowel");
            //else
            //    Console.WriteLine("consonant");
            #endregion

            #region Q6
            //int limit = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= limit; i++)
            //    Console.Write(i + " ");
            //Console.WriteLine();
            #endregion

            #region Q7
            //int mulNumber = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= 12; i++)
            //    Console.Write((mulNumber * i) + " ");
            //Console.WriteLine();
            #endregion

            #region Q8
            //int upperBound = int.Parse(Console.ReadLine());
            //for (int i = 2; i <= upperBound; i += 2)
            //    Console.Write(i + " ");
            //Console.WriteLine();
            #endregion

            #region Q9
            //int baseVal = int.Parse(Console.ReadLine());
            //int exponentVal = int.Parse(Console.ReadLine());
            //int powerResult = 1;
            //for (int i = 0; i < exponentVal; i++)
            //    powerResult *= baseVal;
            //Console.WriteLine(powerResult);
            #endregion

            #region Q10
            //int[] subjects = new int[5];
            //int total = 0;
            //for (int i = 0; i < 5; i++)
            //{
            //    subjects[i] = int.Parse(Console.ReadLine());
            //    total += subjects[i];
            //}
            //double average = total / 5.0;
            //double percentage = (total / 500.0) * 100;
            //Console.WriteLine("Total = " + total);
            //Console.WriteLine("Average = " + average);
            //Console.WriteLine("Percentage = " + percentage);
            //#endregion

            //#region Q11
            //int monthNum = int.Parse(Console.ReadLine());
            //int monthDays = 31;
            //if (monthNum == 2)
            //    monthDays = 28;
            //else if (monthNum == 4 || monthNum == 6 || monthNum == 9 || monthNum == 11)
            //    monthDays = 30;
            //Console.WriteLine("Days = " + monthDays);
            #endregion

            #region Q12
            //int val1 = int.Parse(Console.ReadLine());
            //int val2 = int.Parse(Console.ReadLine());
            //char oper = char.Parse(Console.ReadLine());
            //if (oper == '+') Console.WriteLine(val1 + val2);
            //else if (oper == '-') Console.WriteLine(val1 - val2);
            //else if (oper == '*') Console.WriteLine(val1 * val2);
            //else if (oper == '/')
            //{
            //    if (val2 != 0) Console.WriteLine(val1 / val2);
            //    else Console.WriteLine("Cannot divide by zero");
            //}
            //else Console.WriteLine("Invalid operator");
            #endregion

            #region Q13
            //string strInput = Console.ReadLine();
            //char[] strArr = strInput.ToCharArray();
            //Array.Reverse(strArr);
            //Console.WriteLine(new string(strArr));
            #endregion

            #region Q14
            //int numInput = int.Parse(Console.ReadLine());
            //int reversedNum = 0;
            //while (numInput != 0)
            //{
            //    reversedNum = reversedNum * 10 + numInput % 10;
            //    numInput /= 10;
            //}
            //Console.WriteLine(reversedNum);
            #endregion

            #region Q15
            //int startR = int.Parse(Console.ReadLine());
            //int endR = int.Parse(Console.ReadLine());
            //for (int i = startR; i <= endR; i++)
            //{
            //    if (i < 2) continue;
            //    bool prime = true;
            //    for (int j = 2; j <= (int)Math.Sqrt(i); j++)
            //    {
            //        if (i % j == 0) { prime = false; break; }
            //    }
            //    if (prime) Console.Write(i + " ");
            //}
            //Console.WriteLine();
            #endregion

            #region Q16
            //int decimalNumber = int.Parse(Console.ReadLine());
            //string binary = "";
            //int tempNum = decimalNumber;
            //while (tempNum > 0)
            //{
            //    binary = (tempNum % 2) + binary;
            //    tempNum /= 2;
            //}
            //Console.WriteLine("Binary = " + binary);
            #endregion

            #region Q17
            //double xx1 = double.Parse(Console.ReadLine());
            //double yy1 = double.Parse(Console.ReadLine());
            //double xx2 = double.Parse(Console.ReadLine());
            //double yy2 = double.Parse(Console.ReadLine());
            //double xx3 = double.Parse(Console.ReadLine());
            //double yy3 = double.Parse(Console.ReadLine());
            //if ((yy2 - yy1) * (xx3 - xx2) == (yy3 - yy2) * (xx2 - xx1))
            //    Console.WriteLine("Points on a line");
            //else
            //    Console.WriteLine("Points not on a line");
            #endregion

            #region Q18
            //double hoursWorked = double.Parse(Console.ReadLine());
            //if (hoursWorked >= 2 && hoursWorked <= 3) Console.WriteLine("Highly efficient");
            //else if (hoursWorked > 3 && hoursWorked <= 4) Console.WriteLine("Increase speed");
            //else if (hoursWorked > 4 && hoursWorked <= 5) Console.WriteLine("Training needed");
            //else if (hoursWorked > 5) Console.WriteLine("Leave company");
            //else Console.WriteLine("Invalid input");
            #endregion

            #region Q19
            //int sizeMatrix = int.Parse(Console.ReadLine());
            //for (int i = 0; i < sizeMatrix; i++)
            //{
            //    for (int j = 0; j < sizeMatrix; j++)
            //    {
            //        if (i == j) Console.Write("1 ");
            //        else Console.Write("0 ");
            //    }
            //    Console.WriteLine();
            //}
            //#endregion
            //#region Q20
            //int countNums = int.Parse(Console.ReadLine());
            //int[] numbersArr = new int[countNums];
            //int sumNums = 0;
            //for (int i = 0; i < countNums; i++)
            //{
            //    numbersArr[i] = int.Parse(Console.ReadLine());
            //    sumNums += numbersArr[i];
            //}
            //Console.WriteLine("Sum = " + sumNums);
            #endregion

            #region Q21
            //int sizeArr1 = int.Parse(Console.ReadLine());
            //int[] arrayOne = new int[sizeArr1];
            //int[] arrayTwo = new int[sizeArr1];
            //for (int i = 0; i < sizeArr1; i++) arrayOne[i] = int.Parse(Console.ReadLine());
            //for (int i = 0; i < sizeArr1; i++) arrayTwo[i] = int.Parse(Console.ReadLine());
            //int[] mergedArr = new int[sizeArr1 * 2];
            //for (int i = 0; i < sizeArr1; i++) mergedArr[i] = arrayOne[i];
            //for (int i = 0; i < sizeArr1; i++) mergedArr[sizeArr1 + i] = arrayTwo[i];
            //Array.Sort(mergedArr);
            //foreach (var x in mergedArr) Console.Write(x + " ");
            //Console.WriteLine();
            #endregion

            #region Q22
            //int sizeFreq = int.Parse(Console.ReadLine());
            //int[] freqArray = new int[sizeFreq];
            //for (int i = 0; i < sizeFreq; i++) freqArray[i] = int.Parse(Console.ReadLine());
            //bool[] visitedArr = new bool[sizeFreq];
            //for (int i = 0; i < sizeFreq; i++)
            //{
            //    if (visitedArr[i]) continue;
            //    int cnt = 1;
            //    for (int j = i + 1; j < sizeFreq; j++)
            //    {
            //        if (freqArray[i] == freqArray[j])
            //        {
            //            visitedArr[j] = true;
            //            cnt++;
            //        }
            //    }
            //    Console.WriteLine(freqArray[i] + " occurs " + cnt + " times");
            //}
            #endregion

            #region Q23
            //int lenArr = int.Parse(Console.ReadLine());
            //int[] arrMaxMin = new int[lenArr];
            //for (int i = 0; i < lenArr; i++) arrMaxMin[i] = int.Parse(Console.ReadLine());
            //int maxElement = arrMaxMin[0];
            //int minElement = arrMaxMin[0];
            //for (int i = 1; i < lenArr; i++)
            //{
            //    if (arrMaxMin[i] > maxElement) maxElement = arrMaxMin[i];
            //    if (arrMaxMin[i] < minElement) minElement = arrMaxMin[i];
            //}
            //Console.WriteLine("Max = " + maxElement);
            //Console.WriteLine("Min = " + minElement);
            #endregion

            #region Q24
            //int lenArr24 = int.Parse(Console.ReadLine());
            //int[] arr24 = new int[lenArr24];
            //for (int i = 0; i < lenArr24; i++) arr24[i] = int.Parse(Console.ReadLine());
            //int maxVal = int.MinValue;
            //int secondMaxVal = int.MinValue;
            //for (int i = 0; i < lenArr24; i++)
            //{
            //    if (arr24[i] > maxVal) maxVal = arr24[i];
            //}
            //for (int i = 0; i < lenArr24; i++)
            //{
            //    if (arr24[i] > secondMaxVal && arr24[i] != maxVal) secondMaxVal = arr24[i];
            //}
            //Console.WriteLine("Max = " + maxVal + ", Second Max = " + secondMaxVal);
            #endregion

            #region Q25
            //int lenArr25 = int.Parse(Console.ReadLine());
            //int[] arr25 = new int[lenArr25];
            //for (int i = 0; i < lenArr25; i++) arr25[i] = int.Parse(Console.ReadLine());
            //int longestDist = -1;
            //for (int i = 0; i < lenArr25; i++)
            //{
            //    for (int j = i + 1; j < lenArr25; j++)
            //    {
            //        if (arr25[i] == arr25[j] && (j - i - 1) > longestDist)
            //            longestDist = j - i - 1;
            //    }
            //}
            //Console.WriteLine("Longest distance = " + longestDist);
            #endregion

            #region Q26
            //string sentenceInput = Console.ReadLine();
            //string[] wordsArr = sentenceInput.Split(' ');
            //Array.Reverse(wordsArr);
            //Console.WriteLine(string.Join(" ", wordsArr));
            #endregion

            #region Q27
            //int lenArr27 = int.Parse(Console.ReadLine());
            //int[] arr27 = new int[lenArr27];
            //for (int i = 0; i < lenArr27; i++) arr27[i] = int.Parse(Console.ReadLine());
            //for (int i = lenArr27 - 1; i >= 0; i--) Console.Write(arr27[i] + " ");
            //Console.WriteLine();
            #endregion
        }
    }
}

