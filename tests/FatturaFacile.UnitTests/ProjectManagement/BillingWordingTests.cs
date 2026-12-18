// <copyright file="BillingWordingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The wording of the invoices of the billing engine.</summary>
public sealed class BillingWordingTests
{
    private static readonly PrjSalCertificate Partial = new()
    {
        SalNumber = 2,
        PreviousCompletionPercent = 30m,
        CumulativeCompletionPercent = 60.5m,
        GuaranteeRetentionWithheld = 1500m,
    };

    /// <summary>Without translations the English fallback is filled with the values.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Italian_WithoutTranslations_FillsTheFallback()
    {
        var wording = new BillingWording(new StubTranslator(null));
        var contract = new PrjBillingContract { FiscalJurisdiction = "IT", RetentionGuaranteePercent = 5m, Cig = "ABCDE12345" };

        var line = await wording.ProgressLineAsync(contract, Partial, "P-1 Bridge", CancellationToken.None);
        var advance = await wording.AdvanceLineAsync(contract, Partial, CancellationToken.None);
        var notes = await wording.SalNotesAsync(contract, Partial, "P-1 Bridge", CancellationToken.None);

        Assert.Equal("SAL no. 2 - P-1 Bridge (progress 30.00% -> 60.50%)", line);
        Assert.Equal("Advance payment deduction (SAL no. 2)", advance);
        Assert.Contains("art. 11 par. 6", notes, StringComparison.Ordinal);
        Assert.Contains("5.00%", notes, StringComparison.Ordinal);
        Assert.Contains("1500.00 withheld", notes, StringComparison.Ordinal);
    }

    /// <summary>A private Italian contract has the plain retention note.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Italian_PrivateContract_UsesThePlainRetentionNote()
    {
        var wording = new BillingWording(new StubTranslator(null));
        var contract = new PrjBillingContract { FiscalJurisdiction = "IT", RetentionGuaranteePercent = 10m };

        var notes = await wording.SalNotesAsync(contract, Partial, "P-1", CancellationToken.None);

        Assert.Contains("to be released as per contract", notes, StringComparison.Ordinal);
        Assert.DoesNotContain("art. 11", notes, StringComparison.Ordinal);
    }

    /// <summary>A Swiss contract has the partial and final wording, the retention note and the contract reference.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Swiss_WordsPartialAndFinalInvoices()
    {
        var wording = new BillingWording(new StubTranslator(null));
        var contract = new PrjBillingContract { FiscalJurisdiction = "CH", RetentionGuaranteePercent = 10m, ContractReference = "C-77" };
        var final = new PrjSalCertificate { SalNumber = 3, PreviousCompletionPercent = 60m, CumulativeCompletionPercent = 100m, IsFinal = true };

        var partial = await wording.SalNotesAsync(contract, Partial, "P-1", CancellationToken.None);
        var closing = await wording.ProgressLineAsync(contract, final, "P-1", CancellationToken.None);
        var advance = await wording.AdvanceLineAsync(contract, final, CancellationToken.None);

        Assert.Contains("Akontorechnung", partial, StringComparison.Ordinal);
        Assert.Contains("Garantierueckbehalt", partial, StringComparison.Ordinal);
        Assert.Contains("Contract C-77.", partial, StringComparison.Ordinal);
        Assert.StartsWith("Final settlement (Schlussabrechnung) no. 3", closing, StringComparison.Ordinal);
        Assert.Equal("Deduction of advance payments (statement no. 3)", advance);
    }

    /// <summary>A certificate without retention and a contract without reference have no extra notes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Notes_WithoutRetention_AreTheProgressLine()
    {
        var wording = new BillingWording(new StubTranslator(null));
        var sal = new PrjSalCertificate { SalNumber = 1, CumulativeCompletionPercent = 10m };

        var notes = await wording.SalNotesAsync(new PrjBillingContract { FiscalJurisdiction = "CH" }, sal, "P-1", CancellationToken.None);

        Assert.StartsWith("Partial invoice", notes, StringComparison.Ordinal);
        Assert.DoesNotContain("retention", notes, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>The translations win over the fallback and an Italian contract asks for the Italian locale.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Translations_WinOverTheFallback()
    {
        var translator = new StubTranslator("tradotto");
        var wording = new BillingWording(translator);

        var italian = await wording.StaffAsync(new PrjBillingContract { FiscalJurisdiction = "IT" }, CancellationToken.None);
        var swiss = await wording.CappedAsync(new PrjBillingContract { FiscalJurisdiction = "CH" }, CancellationToken.None);

        Assert.Equal("tradotto", italian);
        Assert.Equal("tradotto", swiss);
        Assert.Equal(["prj.billing.staff", "prj.billing.capped"], translator.Asked.Select(a => a.Key));
        Assert.Equal("it-IT", translator.Asked[0].Locale);
        Assert.Null(translator.Asked[1].Locale);
    }

    /// <summary>The notes of a time and materials invoice name the project and the date.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TimeAndMaterialsNotes_NameTheProjectAndTheDate()
    {
        var wording = new BillingWording(new StubTranslator(null));

        var notes = await wording.TimeAndMaterialsNotesAsync(new PrjBillingContract(), "P-9", new DateOnly(2026, 3, 31), CancellationToken.None);

        Assert.Equal("Project P-9: time and materials up to 2026-03-31", notes);
    }

    private sealed class StubTranslator(string? answer) : ITranslator
    {
        public List<(string Key, string? Locale)> Asked { get; } = [];

        public Task<string?> TranslateAsync(string qualifiedKey, LocaleCode? locale = null, IReadOnlyDictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
        {
            Asked.Add((qualifiedKey, locale?.Value));
            return Task.FromResult(answer);
        }

        public Task<IReadOnlyDictionary<string, string>> GetBundleAsync(LocaleCode locale, string? group = null, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyDictionary<string, string>>(new Dictionary<string, string>(StringComparer.Ordinal));
    }
}
