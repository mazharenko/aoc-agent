using JetBrains.Annotations;
using mazharenko.AoCAgent.Base;
using mazharenko.AoCAgent.Client;
using mazharenko.AoCAgent.Stages;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace mazharenko.AoCAgent;

[PublicAPI]
public class Runner
{
	public Runner()
		: this(GetSessionKey()) { }

	public Runner(string sessionKey) { }

	private static string GetSessionKey()
	{
		DotNetEnv.Env.TraversePath().Load();
		var sessionCookie = DotNetEnv.Env.GetString("SESSION_COOKIE");
		return sessionCookie ?? throw new Exception("Session key value was not found");
	}

	public async Task Run(YearBase year)
	{
		var services = new ServiceCollection()
			.AddSingleton(year)
			.AddSingleton<IAoCClient>(serviceProvider => new AoCCachingClient(
				year.Year,
				new AoCClient(year.Year, GetSessionKey(), serviceProvider.GetRequiredService<IHttpClientFactory>())
			))
			.AddSingleton<IAnsiConsole>(_ => AnsiConsole.Create(new AnsiConsoleSettings()))
			.AddSingleton<RunnerContext>()
			.AddSingleton<RunnerSequence>()
			.AddSingleton<StatsStage>()
			.AddSingleton<CheckExamplesStage>()
			.AddSingleton<ICheckPartExamplesSubStage, CheckPartExamplesSubStage>()
			.AddSingleton<SubmitAnswerSubStage>()
			.AddSingleton<FailedExamplesStage>()
			.AddSingleton<SubmitAnswersStage>()
			.AddHttpClient();
		await using var serviceProvider = services.BuildServiceProvider();
		await serviceProvider.GetRequiredService<RunnerSequence>().Run();
	}
}
