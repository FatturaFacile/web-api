// <copyright file="CustomsProcessingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs;
using FatturaFacile.Application.Customs.Documents;
using FatturaFacile.Application.Customs.Gateways;
using FatturaFacile.Application.Customs.Payloads;
using FatturaFacile.Application.Customs.TradeCompliance;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Customs;

namespace FatturaFacile.UnitTests.Application.Customs;

/// <summary>The channels, payloads, numbers and checks of the processing of declarations.</summary>
public sealed class CustomsProcessingTests
{
    /// <summary>An MRN is 18 to 21 letters and digits.</summary>
    /// <param name="value">The number.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("26IT1234567890ABCD", true)]
    [InlineData(" 26ch12345678901234567 ", true)]
    [InlineData("26IT123", false)]
    [InlineData("26IT1234567890ABC-", false)]
    public void Mrn_HasTheExpectedShape(string value, bool valid) => Assert.Equal(valid, Mrn.IsValid(value));

    /// <summary>A simulated number holds the year and the country.</summary>
    [Fact]
    public void Mrn_IsSimulatedWithYearAndCountry()
    {
        var number = Mrn.Simulated("it", 2026);

        Assert.StartsWith("26IT", number, StringComparison.Ordinal);
        Assert.True(Mrn.IsValid(number));
    }

    /// <summary>The local and sandbox channels answer; an empty payload is rejected.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Gateways_AnswerByChannel()
    {
        var local = await CustomsGateways.For("local", 2026).SubmitAsync("x", CancellationToken.None);
        var passar = await CustomsGateways.For("passar", 2026).SubmitAsync("x", CancellationToken.None);
        var aida = await CustomsGateways.For("aida", 2026).SubmitAsync(" ", CancellationToken.None);

        Assert.StartsWith("LOCAL", local.Mrn, StringComparison.Ordinal);
        Assert.StartsWith("26CH", passar.Mrn, StringComparison.Ordinal);
        Assert.False(aida.IsAccepted);
        Assert.NotNull(aida.RejectionReason);
        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => CustomsGateways.For("edec", 2026).SubmitAsync("x", CancellationToken.None));
    }

    /// <summary>The sandbox payloads carry the lines and the parties.</summary>
    [Fact]
    public void Payloads_CarryTheDeclaration()
    {
        var declaration = new CustomsDeclaration { DeclarationType = CustomsDeclarationTypes.Export, TraderDeclarationNumber = "N-1" };
        CustomsDeclarationItem[] lines = [new CustomsDeclarationItem { LineNumber = 1, Description = "Screws", Preference = true }];
        var party = new CustomsParty("Acme", "Via 1", "6900", "Lugano", "CH", "CHE1");

        var passar = PassarPayloadBuilder.Build(declaration, lines, new CustomsSettings { DeclarantNumber = 7 });
        var aida = AidaPayloadBuilder.Build(declaration, lines, new CustomsSettings(), consignor: null, party);

        Assert.Contains("Screws", passar, StringComparison.Ordinal);
        Assert.Contains("<declarantNumber>7</declarantNumber>", passar, StringComparison.Ordinal);
        Assert.Contains("\"flow\": \"EX\"", aida, StringComparison.Ordinal);
        Assert.Contains("\"vat_number\": \"CHE1\"", aida, StringComparison.Ordinal);
    }

    /// <summary>A caption is printed in both languages, once when they match.</summary>
    [Fact]
    public void Labels_AreBilingual()
    {
        Assert.Equal("Data / Datum", CustomsDocumentLabels.Both("it_de", "date"));
        Assert.Equal("MRN", CustomsDocumentLabels.Both("it_en", "mrn"));
    }

    /// <summary>The MRN and the invoices are required and well formed.</summary>
    [Fact]
    public void Validators_CheckMrnAndInvoices()
    {
        var mrn = new AssignCustomsMrnCommandValidator();
        var invoices = new LinkCustomsInvoicesCommandValidator();
        var tooMany = Enumerable.Range(0, 201).Select(_ => (Guid?)Guid.NewGuid()).ToList();

        Assert.False(mrn.Validate(new AssignCustomsMrnCommand()).IsValid);
        Assert.False(mrn.Validate(new AssignCustomsMrnCommand { Mrn = new("abc") }).IsValid);
        Assert.True(mrn.Validate(new AssignCustomsMrnCommand { Mrn = new("26IT1234567890ABCD") }).IsValid);
        Assert.False(invoices.Validate(new LinkCustomsInvoicesCommand()).IsValid);
        Assert.False(invoices.Validate(new LinkCustomsInvoicesCommand { InvoiceIds = tooMany }).IsValid);
        Assert.False(invoices.Validate(new LinkCustomsInvoicesCommand { InvoiceIds = [null] }).IsValid);
        Assert.True(invoices.Validate(new LinkCustomsInvoicesCommand { InvoiceIds = [Guid.NewGuid()] }).IsValid);
    }

    /// <summary>Until decisions are archived, there are none.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Assessments_AreEmptyForNow() =>
        Assert.Empty(await new EmptyCustomsAssessmentReader().ListAsync(CancellationToken.None));
}
