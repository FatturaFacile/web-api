// <copyright file="PlatformRowWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.PlatformScalability;

namespace FatturaFacile.UnitTests.PlatformScalability;

/// <summary>Formats of the streamed and exported files.</summary>
public sealed class PlatformRowWriterTests
{
    /// <summary>Every format writes the row; CSV neutralises formulas but keeps negative numbers.</summary>
    /// <param name="format">The format.</param>
    /// <param name="expected">A fragment of the output.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("csv", "'=cmd,-5,\"a,b\"")]
    [InlineData("json", "\"name\":\"=cmd\"")]
    [InlineData("ndjson", "\"amount\":-5")]
    [InlineData("xml", "<row><name>=cmd</name><amount>-5</amount><note>a,b</note></row>")]
    public async Task Writes_EveryFormat(string format, string expected)
    {
        var output = new MemoryStream();
        await using var disposal = output.ConfigureAwait(true);
        var writer = new PlatformRowWriter(output, format, ["name", "amount", "note"]);

        await writer.BeginAsync(CancellationToken.None);
        await writer.RowAsync(["=cmd", -5m, "a,b"], CancellationToken.None);
        await writer.EndAsync(CancellationToken.None);

        Assert.Contains(expected, Encoding.UTF8.GetString(output.ToArray()), StringComparison.Ordinal);
    }
}
