using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using Spectre.Console.Testing;

namespace AoCAgent.Tests.Stages;

internal class CheckPartExamplesSubStageTests
{
	[Test]
	public async Task Should_Return_NoExamples_When_No_Examples()
	{
		var part = FakePart.Strict;
		A.CallTo(() => part.Settings)
			.Returns(new Settings
			{
				ManualInterpretation = false,
				BypassNoExamples = false
			});
		A.CallTo(() => part.GetExamples()).Returns([]);

		var result = RunExamples(part);
		result.Value.Value.ShouldBe(new NoExamples());
		await Verify(result.Console);
	}

	[Test]
	public async Task Should_Return_SkipNoExamples_When_No_Examples_And_Bypass()
	{
		var part = FakePart.Strict;
		A.CallTo(() => part.Settings)
			.Returns(new Settings
			{
				ManualInterpretation = false,
				BypassNoExamples = true
			});
		A.CallTo(() => part.GetExamples()).Returns([]);

		var result = RunExamples(part);
		result.Value.Value.ShouldBe(new SkipNoExamples());
		await Verify(result.Console);
	}

	[Test]
	public async Task Should_Return_AllCorrect_When_All_Correct()
	{
		var part = FakePart.Strict;
		A.CallTo(() => part.Settings)
			.Returns(new Settings
			{
				ManualInterpretation = false,
				BypassNoExamples = false
			});

		var examples = new List<NamedExample>();

		var intExpectation = 456988;
		var intResult = intExpectation;
		examples.Add(
			FakeExample.Create(intExpectation, intResult).Named("exampleValueTypeViaAdapter")
		);

		var referenceTypeExpectation = A.Fake<IType>();
		var referenceTypeResult = A.Fake<IType>();
		A.CallTo(() => referenceTypeResult.Equals(referenceTypeExpectation)).Returns(true);
		examples.Add(FakeExample.Create(referenceTypeExpectation, referenceTypeResult).Named("exampleReferenceType"));

		A.CallTo(() => part.GetExamples()).Returns(examples);

		var result = RunExamples(part);
		result.Value.Value.ShouldBe(new AllCorrect());
		await Verify(result.Console);
	}

	[Test]
	public async Task Should_Return_NotImplemented_When_Any_Not_Implemented()
	{
		var part = FakePart.Strict;
		A.CallTo(() => part.Settings)
			.Returns(new Settings
			{
				ManualInterpretation = false,
				BypassNoExamples = false
			});

		var examples = new List<NamedExample>
		{
			FakeExample.Create("42", "42")
				.Named("correctExample"),
			FakeExample.Create("42", "41")
				.Named("failedExample"),
			FakeExample.Create("42", () => throw new NotImplementedException())
				.Named("notImplementedExample")
		};

		A.CallTo(() => part.GetExamples()).Returns(examples);

		var result = RunExamples(part);
		result.Value.Value.ShouldBe(new NotImplemented());
		await Verify(result.Console);
	}

	[Test]
	public async Task Should_Return_Failed_For_Failed_Examples()
	{
		var part = FakePart.Strict;
		A.CallTo(() => part.Settings)
			.Returns(new Settings
			{
				ManualInterpretation = false,
				BypassNoExamples = false
			});


		var failedExample = FakeExample.Create("42", "41")
			.Named("failedExample");
		var correctExample = FakeExample.Create("42", "42")
			.Named("correctExample");
		var failedWithExceptionExample = FakeExample.Create("42", () => throw new Exception("failed with exception"))
			.Named("failedWithExceptionExample");

		var customTypeExpectation = A.Fake<IType>();
		var customTypeResult = A.Fake<IType>();
		A.CallTo(() => customTypeResult.Equals(customTypeExpectation)).Returns(false);
		var failedCustomTypeExample =
			FakeExample.Create(customTypeExpectation, customTypeResult, "actualCustomTypeFormatted")
				.Named("failedWithExceptionExample");
		
		var examples = new List<NamedExample>
		{
			failedExample,
			correctExample,
			failedWithExceptionExample,
			failedCustomTypeExample
		};

		A.CallTo(() => part.GetExamples()).Returns(examples);
		var result = RunExamples(part);
		var failedExamples = result.Value.Value.ShouldBeOfType<Failed>().FailedExamples;
		failedExamples[0].example.ShouldBeSameAs(failedExample);
		failedExamples[0].actual.ShouldBe("41");
		failedExamples[0].exception.ShouldBeNull();

		failedExamples[1].example.ShouldBeSameAs(failedWithExceptionExample);
		failedExamples[1].actual.ShouldBeNull();
		failedExamples[1].exception.ShouldNotBeNull();
		failedExamples[1].exception?.Message.ShouldBe("failed with exception");

		failedExamples[2].example.ShouldBeSameAs(failedCustomTypeExample);
		failedExamples[2].actual.ShouldBe("actualCustomTypeFormatted");
		failedExamples[2].exception.ShouldBeNull();

		await Verify(result.Console);
	}

	private static ConsoleEffect<CheckExamplesResult> RunExamples(IPart part)
	{
		var services = new ServiceCollection();
		var console = new TestConsole().EmitAnsiSequences();
		services.AddSingleton<IAnsiConsole>(console);

		var stage = new CheckPartExamplesSubStage(new RunnerContext(FakeYear.Default, services.BuildServiceProvider()));
		var value = stage.CheckExamples(part.RunnerPart(10, 2));
		return new ConsoleEffect<CheckExamplesResult>
		{
			Console = console.Output, 
			Value = value
		};
	}

	// ReSharper disable once MemberCanBePrivate.Global
	internal interface IType;
}