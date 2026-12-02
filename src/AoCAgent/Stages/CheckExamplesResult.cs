using mazharenko.AoCAgent.Base;

namespace mazharenko.AoCAgent.Stages;

public union CheckExamplesResult(AllCorrect, NotImplemented, NoExamples, SkipNoExamples, Failed);

public record AllCorrect;

public record NotImplemented;

public record NoExamples;

public record SkipNoExamples;

public record Failed(IList<(NamedExample example, string? actual, Exception? exception)> FailedExamples);