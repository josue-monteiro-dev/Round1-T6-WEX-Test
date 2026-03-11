namespace App.Models;

public sealed record BracketValidationResult(
	bool IsValid,
	int ErrorIndex,
	string Message);
