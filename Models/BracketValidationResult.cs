namespace Round1_T6_WEX_Test.Models;

public sealed record BracketValidationResult(
	bool IsValid,
	int ErrorIndex,
	string Message);
