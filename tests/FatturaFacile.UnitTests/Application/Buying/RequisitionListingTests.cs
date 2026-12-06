// <copyright file="RequisitionListingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionListingTests
{
    [Theory]
    [InlineData("id")]
    [InlineData("requisition_number")]
    [InlineData("title")]
    [InlineData("requester_user_id")]
    [InlineData("cost_center_id")]
    [InlineData("urgency")]
    [InlineData("total_estimated_amount")]
    [InlineData("status")]
    [InlineData("is_locked")]
    [InlineData("approved_at")]
    [InlineData("created_at")]
    public void Columns_ExposeTheStoredAttributes(string column) =>
        Assert.True(RequisitionListing.Columns.TryGet(column, out _));

    [Fact]
    public void Columns_DoNotExposeUnknownAttributes() =>
        Assert.False(RequisitionListing.Columns.TryGet("approval_chain", out _));
}
