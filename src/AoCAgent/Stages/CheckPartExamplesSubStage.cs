using mazharenko.AoCAgent.Base;
using Spectre.Console;

namespace mazharenko.AoCAgent.Stages;

internal interface ICheckPartExamplesSubStage
{
	CheckExamplesResult CheckExamples(RunnerPart part);
}

internal class CheckPartExamplesSubStage(RunnerContext runnerContext) : ICheckPartExamplesSubStage
{
	public CheckExamplesResult CheckExamples(RunnerPart part)
	{
		var examples = part.Part.GetExamples().Where(e => e.Example is not null).ToList();
		if (examples.Count == 0 && part.Part.Settings.BypassNoExamples)
		{
			runnerContext.Console.MarkupLine($"Day {part.Day:00} Part {part.PartNum} - [green bold]no examples[/]");
			return new SkipNoExamples();
		}

		if (examples.Count == 0)
		{
			runnerContext.Console.MarkupLine($"Day {part.Day:00} Part {part.PartNum} - [grey]no examples[/]");
			return new NoExamples();
		}

		IList<(NamedExample, string?, Exception?)> failedExamples = new List<(NamedExample, string?, Exception?)>();
		foreach (var example in examples)
		{
			try
			{
				var actual = example.Example.RunFormat(out var actualFormatted);
				if (!Equals(actual, example.Example.Expectation))
					failedExamples.Add((example, actualFormatted, null));
			}
			catch (NotImplementedException)
			{
				runnerContext.Console.MarkupLine($"Day {part.Day:00} Part {part.PartNum} - [grey]not implemented[/]");
				return new NotImplemented();
			}
			catch (Exception e)
			{
				failedExamples.Add((example, null, e));
			}
		}

		if (failedExamples.Count == 0)
		{
			runnerContext.Console.MarkupLine($"Day {part.Day:00} Part {part.PartNum} - [green bold]all correct[/]");
			return new AllCorrect();
		}

		runnerContext.Console.MarkupLine($"Day {part.Day:00} Part {part.PartNum} - [red]failed {failedExamples.Count} examples[/]");
		return new Failed(failedExamples);
	}
}