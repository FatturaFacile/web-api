// <copyright file="LegalActAnalyzerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;

namespace FatturaFacile.UnitTests.CertifiedMail;

/// <summary>
/// Tests of the legal reader.
/// </summary>
public sealed class LegalActAnalyzerTests
{
    /// <summary>A Swiss payment order is recognized with amount, debtor number and statutory term.</summary>
    [Fact]
    public void Analyze_SwissPaymentOrder()
    {
        var analysis = LegalActAnalyzer.Analyze(
            "Betreibungsamt Zürich. Zahlungsbefehl. Forderung CHF 2'500.00 gegen CHE-123.456.789. Sie können Rechtsvorschlag erheben.",
            "Zahlungsbefehl",
            "CH");

        Assert.Equal(CertifiedMailVocabulary.DebtEnforcement, analysis.Category);
        Assert.Equal("CH", analysis.Jurisdiction);
        Assert.Equal("de", analysis.Language);
        Assert.Equal(2500m, analysis.Amount);
        Assert.Equal("CHF", analysis.Currency);
        Assert.Contains("CHE-123.456.789", analysis.TaxIds);
        Assert.Equal("ch_schkg_art74_rechtsvorschlag_10d", Assert.Single(analysis.Clauses).RuleCode);
    }

    /// <summary>An explicit term wins over the statutory one.</summary>
    [Fact]
    public void Analyze_ExplicitTerm()
    {
        var analysis = LegalActAnalyzer.Analyze(
            "Atto di precetto. Si intima di pagare EUR 1.250,50 entro 10 giorni dalla notifica. P.IVA 01234567890. Pratica n. AB/2026/77.",
            subject: null,
            "IT");

        Assert.Equal("it", analysis.Language);
        Assert.Equal(1250.50m, analysis.Amount);
        Assert.Contains("IT01234567890", analysis.TaxIds);
        Assert.Equal("AB/2026/77", analysis.CaseReference);
        var clause = Assert.Single(analysis.Clauses);
        Assert.True(clause.Explicit);
        Assert.Equal(10, clause.Value);
    }

    /// <summary>A plain message is ordinary and has no terms.</summary>
    [Fact]
    public void Analyze_OrdinaryMessage()
    {
        var analysis = LegalActAnalyzer.Analyze("Please find the minutes of our meeting attached.", "Minutes", hint: null);

        Assert.Equal(CertifiedMailVocabulary.OrdinaryCommunication, analysis.Category);
        Assert.Equal("en", analysis.Language);
        Assert.Empty(analysis.Clauses);
    }
}
