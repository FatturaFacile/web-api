// <copyright file="HealthExpenseCsvTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.HealthExpenses;

namespace FatturaFacile.UnitTests.HealthExpenses;

/// <summary>Tests of the export file.</summary>
public sealed class HealthExpenseCsvTests
{
    [Fact]
    public void ToBytes_QuotesEveryCell_AndNeutralisesFormulas()
    {
        var bytes = HealthExpenseCsv.ToBytes([new HealthExpenseExportRow { DocumentNumber = "=1+1", TraceablePayment = "NO" }]);

        var text = Encoding.UTF8.GetString(bytes);

        Assert.Equal(Encoding.UTF8.GetPreamble(), bytes[..3]);
        Assert.Contains("\"pIva\";\"dataEmissione\"", text, StringComparison.Ordinal);
        Assert.DoesNotContain("\"=1+1\"", text, StringComparison.Ordinal);
        Assert.Contains("\"NO\"", text, StringComparison.Ordinal);
        Assert.EndsWith("\r\n", text, StringComparison.Ordinal);
    }
}
