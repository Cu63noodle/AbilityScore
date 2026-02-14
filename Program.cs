// See https://aka.ms/new-console-template for more information
using AbilityScore;
/// <summary>
/// 主程式進入點。
/// 負責與使用者互動，讀取輸入並計算 Ability Score。
/// </summary>
AbilityScoreCalculator calculator = new AbilityScoreCalculator();

while (true)
{   
    // 讀取並更新能力計算所需的參數
    calculator.RollResult = ReadInt(calculator.RollResult, "Starting 4d6 roll");
    calculator.DivideBy = ReadDouble(calculator.DivideBy, "Divide by");
    calculator.AddAmount = ReadInt(calculator.AddAmount, "Add amount");
    calculator.Minimum = ReadInt(calculator.Minimum, "Minimum");

    // 執行能力值計算
    calculator.CalculateAbilityScore();

    Console.WriteLine("Calculated score: " + calculator.Score);
    Console.WriteLine("Press Q to quit, any other key to continue");
    char keyChar = Console.ReadKey(true).KeyChar;
    if ((keyChar == 'Q') || (keyChar == 'q')) return;

}

/// <summary>
/// 從使用者讀取整數輸入。
/// 若輸入格式不正確，則回傳提供的預設值。
/// </summary>
/// <param name="defaultValue">
/// 當使用者未輸入或輸入格式錯誤時所使用的預設值。
/// </param>
/// <param name="prompt">
/// 顯示給使用者的提示訊息。
/// </param>
/// <returns>
/// 使用者輸入的整數值；若輸入無效則回傳 defaultValue。
/// </returns>
static int ReadInt(int defaultValue, string prompt)
{
    Console.WriteLine(prompt + "[" + defaultValue + "]");
    string? line = Console.ReadLine();
    if (int.TryParse(line, out int value))
    {
        Console.WriteLine(" using value " + value); return value;
    }
    else
    {
        Console.WriteLine(" using defaultValue" + defaultValue); return defaultValue;
    }

}

/// <summary>
/// 從使用者讀取浮點數（double）輸入。
/// 若輸入格式不正確，則回傳提供的預設值。
/// </summary>
/// <param name="defaultValue">
/// 當使用者未輸入或輸入格式錯誤時所使用的預設值。
/// </param>
/// <param name="prompt">
/// 顯示給使用者的提示訊息。
/// </param>
/// <returns>
/// 使用者輸入的 double 值；若輸入無效則回傳 defaultValue。
/// </returns>
static double ReadDouble(double defaultValue, string prompt)
{
    Console.WriteLine(prompt + " [" + defaultValue + "]");
    string? line = Console.ReadLine();
    if(double.TryParse(line, out double value))
    {
        Console.WriteLine(" using value " + value); return value;
    }
    else
    {
        Console.WriteLine(" using defaultValue " + defaultValue); return defaultValue;
    }
}
