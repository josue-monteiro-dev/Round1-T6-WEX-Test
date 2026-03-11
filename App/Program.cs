using Microsoft.Extensions.Logging;
using Round1_T6_WEX_Test.Services;

Console.WriteLine("Hello, World!");

//Examples
//([Age > 65] + { Years_Service > 10}) * Base_Rate
//(True, -1)
//{ Premium_Total + [Discount_Rate} *1.1]
//(False, 31)
//'(', ')', '{', '}', '[', ']',
//(True, -1)

static void Main(string[] args)
{
	using var loggerFactory = LoggerFactory.Create(builder => { });
	var logger = loggerFactory.CreateLogger<Program>();

	var validator = new BracketValidator();

	var expressions = new List<string>();

	if (args.Length > 0)
	{
		expressions.AddRange(args);
	}
	else
	{
		logger.LogInformation("Reading expressions from command line. Press ENTER on empty line to stop.");

		while (true)
		{
			var line = Console.ReadLine();

			if (string.IsNullOrWhiteSpace(line))
				break;

			expressions.Add(line);
		}
	}

	foreach (var expression in expressions)
	{
		var result = validator.Validate(expression);

		logger.LogInformation("Expression: {Expression}", expression);
		logger.LogInformation(
			"Valid: {IsValid}, ErrorIndex: {ErrorIndex}, Message: {Message}",
			result.IsValid,
			result.ErrorIndex,
			result.Message);

		Console.WriteLine();
	}
}
