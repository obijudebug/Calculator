bool calc = true;

while (calc)
{
    Console.WriteLine($"Консольный калькулятор");

    /* Осведовляем пользователя о первом числе */

    Console.WriteLine($"Введите первое число:");
    double firstNumber;
    string Input1 = Console.ReadLine();
    bool success1 = double.TryParse(Input1, out firstNumber);

    /* Осведовляем пользователя о втором числе */
    Console.WriteLine($"Введите второе число:");
    double secondNumber;
    string Input2 = Console.ReadLine();
    bool success2 = double.TryParse(Input2, out secondNumber);


    /* Выбор оператора */
    Console.WriteLine($"Выберите оператор для выполнения операции: '+', '-', '*', '/'");
    char usingOperator = Console.ReadLine()[0];


    /*--- Результат --- */
    double result = usingOperator
        switch
    {
        '+' => firstNumber + secondNumber,
        '-' => firstNumber - secondNumber,
        '*' => firstNumber * secondNumber,
        '/' => firstNumber / secondNumber,

        _ => 0

    };

    /* Проверка деления */
    if (usingOperator == '/' && secondNumber == 0)
    {
        Console.WriteLine($"На 0 делить нельзя");
    }
    else
    {
        Console.WriteLine($"Результат: {result}");
    }
}