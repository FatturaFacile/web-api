// <copyright file="TaxF24FlowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.UnitTests.TaxPayments;

/// <summary>Tests <see cref="TaxF24FlowBuilder"/> and <see cref="TaxQuietanzaReader"/>.</summary>
public sealed class TaxF24FlowTests
{
    private static readonly DateTime CreatedAt = new(2026, 3, 1, 10, 20, 30, DateTimeKind.Utc);

    /// <summary>Every record of both flows has its fixed length and sections keep their order.</summary>
    [Fact]
    public void Flows_HaveFixedRecords()
    {
        var f24 = new TaxF24Delegation
        {
            Reference = "F24-2026-0001",
            PaymentDueDate = new DateOnly(2026, 3, 16),
            TaxpayerFiscalCode = "ABCDEF12G34H567I",
            TaxpayerName = "Caffè & Co",
            TotalDebit = 150.5m,
            FinalNetBalance = 150.5m,
        };
        TaxF24Line[] lines =
        [
            new() { Section = TaxF24Sections.Inps, TaxCode = "DM10", DebitAmount = 50m, ReferenceNumber = "123" },
            new() { Section = TaxF24Sections.Erario, TaxCode = "6001", DebitAmount = 100.5m, ReferenceYear = "2026", Position = 1 },
        ];

        var cbi = TaxF24FlowBuilder.Cbi(f24, lines, CreatedAt).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        var entratel = TaxF24FlowBuilder.Entratel(f24, lines, CreatedAt, "12345678901").Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.All(cbi, r => Assert.Equal(TaxF24FlowBuilder.CbiLength, r.Length));
        Assert.All(entratel, r => Assert.Equal(TaxF24FlowBuilder.EntratelLength, r.Length));
        Assert.Equal(6, cbi.Length);
        Assert.StartsWith("IB2026000120260301F24", cbi[0], StringComparison.Ordinal);
        Assert.Contains("CAFFE  CO", cbi[2], StringComparison.Ordinal);
        Assert.StartsWith("300001E6001", cbi[3], StringComparison.Ordinal);
        Assert.StartsWith("300002PDM10", cbi[4], StringComparison.Ordinal);
        Assert.StartsWith("EF000006000000000015050", cbi[5], StringComparison.Ordinal);
        Assert.StartsWith("A12345678901", entratel[0], StringComparison.Ordinal);
        Assert.StartsWith("Z000001000002", entratel[^1], StringComparison.Ordinal);
    }

    /// <summary>The protocol and the date are read from text and XML receipts.</summary>
    /// <param name="content">The receipt.</param>
    /// <param name="protocol">The protocol.</param>
    /// <param name="day">The date.</param>
    [Theory]
    [InlineData("Protocollo telematico: 26031612345678901/000001 del 16/03/2026", "26031612345678901/000001", "2026-03-16")]
    [InlineData("<r><p>PROTOCOLLO 1234567890</p><d>2026-03-17</d></r>", "1234567890", "2026-03-17")]
    [InlineData("%PDF-1.7 99/99/2026", null, null)]
    public void Read_FindsProtocolAndDate(string content, string? protocol, string? day)
    {
        var (foundProtocol, paidOn) = TaxQuietanzaReader.Read(Encoding.UTF8.GetBytes(content));

        Assert.Equal(protocol, foundProtocol);
        Assert.Equal(day, paidOn?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
    }
}
