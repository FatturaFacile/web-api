// <copyright file="SupplierBankChangeDeskTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.UnitTests.SupplierPortals;

/// <summary>What a supplier sees of its bank detail changes.</summary>
public sealed class SupplierBankChangeDeskTests
{
    /// <summary>Only the ends of an IBAN stay visible.</summary>
    /// <param name="iban">The IBAN.</param>
    /// <param name="masked">The expected text.</param>
    [Theory]
    [InlineData("CH9300762011623852957", "CH93*************2957")]
    [InlineData("12345678", "********")]
    public void Mask_HidesTheMiddle(string iban, string masked) => Assert.Equal(masked, SupplierBankChangeDesk.Mask(iban));

    /// <summary>The rejection reason is shown only for a rejected request.</summary>
    [Fact]
    public void ToOwnDto_ShowsTheReasonOnlyWhenRejected()
    {
        var change = new SupplierBankChange { Iban = "CH9300762011623852957", Status = "pending", RejectionReason = "internal" };
        Assert.Null(SupplierBankChangeDesk.ToOwnDto(change).RejectionReason);
        change.Status = "rejected";
        Assert.Equal("internal", SupplierBankChangeDesk.ToOwnDto(change).RejectionReason);
    }
}
