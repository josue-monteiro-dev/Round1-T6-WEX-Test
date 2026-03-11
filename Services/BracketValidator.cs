using Round1_T6_WEX_Test.Models;

namespace Round1_T6_WEX_Test.Services;

public interface IBracketValidator
{
	BracketValidationResult Validate(string expression);
}

public sealed class BracketValidator : IBracketValidator
{
	private static readonly HashSet<char> OpeningBrackets = ['(', '{', '['];

	private static readonly Dictionary<char, char> ClosingToOpening = new()
	{
		[')'] = '(',
		['}'] = '{',
		[']'] = '['
	};

	public BracketValidationResult Validate(string expression)
	{
		if (expression is null)
		{
			return new BracketValidationResult(
				IsValid: false,
				ErrorIndex: -1,
				Message: "Expression cannot be null.");
		}

		var stack = new Stack<(char Bracket, int Index)>();

		for (int i = 0; i < expression.Length; i++)
		{
			char current = expression[i];

			if (OpeningBrackets.Contains(current))
			{
				stack.Push((current, i));
				continue;
			}

			if (ClosingToOpening.TryGetValue(current, out char expectedOpening))
			{
				if (stack.Count == 0)
				{
					return new BracketValidationResult(
						IsValid: false,
						ErrorIndex: i,
						Message: $"Unexpected closing bracket '{current}' at position {i}.");
				}

				var last = stack.Pop();

				if (last.Bracket != expectedOpening)
				{
					return new BracketValidationResult(
						IsValid: false,
						ErrorIndex: i,
						Message: $"Mismatched closing bracket '{current}' at position {i}. Expected match for '{last.Bracket}' opened at position {last.Index}.");
				}
			}
		}

		if (stack.Count > 0)
		{
			var unclosed = stack.Pop();

			return new BracketValidationResult(
				IsValid: false,
				ErrorIndex: unclosed.Index,
				Message: $"Unclosed opening bracket '{unclosed.Bracket}' at position {unclosed.Index}.");
		}

		return new BracketValidationResult(
			IsValid: true,
			ErrorIndex: -1,
			Message: "Expression brackets are valid.");
	}
}
