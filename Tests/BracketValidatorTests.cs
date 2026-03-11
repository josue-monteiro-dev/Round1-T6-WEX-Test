using App.Services;

namespace Tests;

public class BracketValidatorTests
{
	private readonly BracketValidator _validator = new();


	[Theory]
	[InlineData("([Age > 65] + { Years_Service > 10}) * Base_Rate", true, -1)]
	[InlineData("{ Premium_Total + [Discount_Rate} * 1.1]", false, 32)]
	[InlineData("'(', ')', '{', '}', '[', ']'", true, -1)]
	public void Should_Return_Valid(string expression, bool isValid, int errorIndex)
	{
		var result = _validator.Validate(expression);

		Assert.Equal(result.IsValid, isValid);
		Assert.Equal(result.ErrorIndex, errorIndex);
	}

	[Fact]
	public void Should_Return_Valid_When_Brackets_Are_Correct()
	{
		var result = _validator.Validate("([Age > 65] + {Years_Service > 10}) * Base_Rate");

		Assert.True(result.IsValid);
		Assert.Equal(-1, result.ErrorIndex);
	}

	[Fact]
	public void Should_Return_Invalid_When_Brackets_Are_Mismatched()
	{
		var result = _validator.Validate("{ Premium_Total + [Discount_Rate} * 1.1]");

		Assert.False(result.IsValid);
		Assert.Equal(32, result.ErrorIndex);
	}

	[Fact]
	public void Should_Return_Invalid_When_There_Is_Unclosed_Opening()
	{
		var result = _validator.Validate("([abc]");

		Assert.False(result.IsValid);
	}

	[Fact]
	public void Should_Return_Invalid_When_Input_Is_Null()
	{
		var result = _validator.Validate(null!);

		Assert.False(result.IsValid);
		Assert.Equal(-1, result.ErrorIndex);
	}
}