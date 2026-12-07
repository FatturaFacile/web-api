// <copyright file="PostingRefusalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PostingRefusalTests
{
    [Fact]
    public void Reason_JoinsTheMessagesOfTheError()
    {
        var error = new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["ledger"] = ["No default posting account.", "Choose one."],
            ["fiscal_period"] = ["Period closed."],
        });

        Assert.Equal("No default posting account. Choose one. Period closed.", PostingRefusal.Reason(error));
    }

    [Fact]
    public void Reason_FallsBackToTheMessageWhenTheErrorCarriesNone() =>
        Assert.Equal("Plain failure", PostingRefusal.Reason(new RequestValidationException("Plain failure")));

    [Fact]
    public void Reason_RejectsANullError() =>
        Assert.Throws<ArgumentNullException>(() => PostingRefusal.Reason(null!));
}
