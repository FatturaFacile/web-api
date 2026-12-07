// <copyright file="Us1099ErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class Us1099ErrorsTests
{
    [Fact]
    public void Missing_BuildsTheNotFoundErrors()
    {
        Assert.Equal(Us1099Errors.RecipientNotFound, Us1099Errors.RecipientMissing().Code);
        Assert.Equal(Us1099Errors.PaymentNotFound, Us1099Errors.PaymentMissing().Code);
        _ = Assert.IsType<EntityNotFoundException>(Us1099Errors.PaymentMissing(), exactMatch: false);
    }

    [Fact]
    public void Refuse_ReportsTheField()
    {
        var error = Us1099Errors.Refuse("box", "Bad box.");

        Assert.Equal("Bad box.", Assert.Single(error.Errors["box"]));
    }

    [Fact]
    public void BoxOutsideForm_ReportsTheBox()
    {
        var error = Us1099Errors.BoxOutsideForm();

        Assert.Equal("The selected box is invalid for the form.", Assert.Single(error.Errors["box"]));
    }
}
