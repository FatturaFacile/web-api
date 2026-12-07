// <copyright file="UsTaxErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UsTaxErrorsTests
{
    [Fact]
    public void Missing_BuildsTheNotFoundErrors()
    {
        Assert.Equal(UsTaxErrors.JurisdictionNotFound, UsTaxErrors.JurisdictionMissing().Code);
        Assert.Equal(UsTaxErrors.RateNotFound, UsTaxErrors.RateMissing().Code);
        Assert.Equal(UsTaxErrors.NexusNotFound, UsTaxErrors.NexusMissing().Code);
        Assert.Equal(UsTaxErrors.CertificateNotFound, UsTaxErrors.CertificateMissing().Code);
        _ = Assert.IsType<EntityNotFoundException>(UsTaxErrors.RateMissing(), exactMatch: false);
    }

    [Fact]
    public void Refuse_ReportsTheField()
    {
        var error = UsTaxErrors.Refuse("zip", "Bad zip.");

        Assert.Equal("Bad zip.", Assert.Single(error.Errors["zip"]));
    }

    [Fact]
    public void EndBeforeStart_NamesBothFields()
    {
        var error = UsTaxErrors.EndBeforeStart("effective_to", "effective_from");

        Assert.Equal("The effective to field must be a date after or equal to effective from.", Assert.Single(error.Errors["effective_to"]));
    }

    [Fact]
    public void EndBeforeStart_RejectsMissingFields()
    {
        _ = Assert.Throws<ArgumentNullException>(() => UsTaxErrors.EndBeforeStart(null!, "a"));
        _ = Assert.Throws<ArgumentNullException>(() => UsTaxErrors.EndBeforeStart("a", null!));
    }
}
