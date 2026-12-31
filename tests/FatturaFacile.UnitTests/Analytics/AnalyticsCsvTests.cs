// <copyright file="AnalyticsCsvTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Analytics;

namespace FatturaFacile.UnitTests.Analytics;

public sealed class AnalyticsCsvTests
{
    [Fact]
    public void Write_NeutralisesFormulasAndQuotesSeparators()
    {
        var bytes = AnalyticsCsv.Write(["a", "b", "c"], [["=1+1", "x;y", -5m], [null, new DateOnly(2026, 1, 2), "say \"hi\""]]);

        var text = Encoding.UTF8.GetString(bytes.Span[3..]);

        Assert.Equal(Encoding.UTF8.GetPreamble(), bytes.Span[..3].ToArray());
        Assert.Equal("a;b;c\r\n'=1+1;\"x;y\";-5\r\n;2026-01-02;\"say \"\"hi\"\"\"\r\n", text);
    }
}
