// <copyright file="BankLineMatchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class BankLineMatchTests
{
    [Fact]
    public void Matched_CarriesTheDocument()
    {
        var id = Guid.NewGuid();

        var match = BankLineMatch.Matched(BankingVocabulary.InvoiceMatch, id);

        Assert.True(match.IsMatch);
        Assert.Equal((BankingVocabulary.InvoiceMatch, id, null), (match.DocumentType, match.DocumentId, match.ExceptionCode));
    }

    [Fact]
    public void Exception_CarriesTheCodeAndTheOptionalCandidate()
    {
        var id = Guid.NewGuid();

        var plain = BankLineMatch.Exception(BankingVocabulary.Unmatched);
        var withCandidate = BankLineMatch.Exception(BankingVocabulary.AmountMismatch, id);

        Assert.False(plain.IsMatch);
        Assert.Null(plain.DocumentId);
        Assert.Equal((BankingVocabulary.AmountMismatch, id), (withCandidate.ExceptionCode, withCandidate.DocumentId));
    }
}
