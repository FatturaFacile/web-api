// <copyright file="PayloadReaderSweepTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Api.Errors;

namespace FatturaFacile.IntegrationTests.Sweeps;

/// <summary>Feeds every request reader bodies, query strings and forms of any shape.</summary>
public sealed class PayloadReaderSweepTests
{
    [Fact]
    public async Task RequestReaders_AnswerAnyShapeOfInputWithoutServerErrors()
    {
        var readers = PayloadInvoker.Readers(typeof(ProblemMapper).Assembly);
        var failures = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var reader in readers)
        {
            await PayloadInvoker.RunAsync(reader, failures);
        }

        Assert.True(readers.Count >= 500, string.Create(CultureInfo.InvariantCulture, $"Only {readers.Count} request readers were found."));
        Assert.True(failures.Count == 0, string.Join('\n', failures));
    }
}
