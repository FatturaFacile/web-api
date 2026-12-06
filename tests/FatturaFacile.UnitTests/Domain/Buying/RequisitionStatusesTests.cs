// <copyright file="RequisitionStatusesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;

namespace FatturaFacile.UnitTests.Domain.Buying;

public sealed class RequisitionStatusesTests
{
    [Theory]
    [InlineData(RequisitionStatuses.Draft, false, true)]
    [InlineData(RequisitionStatuses.BudgetExceededBlocked, false, true)]
    [InlineData(RequisitionStatuses.Rejected, false, false)]
    [InlineData(RequisitionStatuses.Rejected, true, true)]
    [InlineData(RequisitionStatuses.PendingApproval, true, false)]
    [InlineData(RequisitionStatuses.Approved, true, false)]
    public void IsEditable_AndIsSubmittable_FollowTheStatusAndTheVocabulary(string status, bool legacy, bool expected)
    {
        Assert.Equal(expected, RequisitionStatuses.IsEditable(status, legacy));
        Assert.Equal(expected, RequisitionStatuses.IsSubmittable(status, legacy));
    }

    [Theory]
    [InlineData(RequisitionStatuses.Approved, true)]
    [InlineData(RequisitionStatuses.PartiallyConverted, true)]
    [InlineData(RequisitionStatuses.Converted, false)]
    [InlineData(RequisitionStatuses.Draft, false)]
    public void IsConvertible_AcceptsApprovedAndPartiallyConverted(string status, bool expected) =>
        Assert.Equal(expected, RequisitionStatuses.IsConvertible(status));

    [Theory]
    [InlineData(RequisitionStatuses.Approved, true)]
    [InlineData(RequisitionStatuses.Sourcing, true)]
    [InlineData(RequisitionStatuses.PartiallyConverted, true)]
    [InlineData(RequisitionStatuses.Cancelled, false)]
    [InlineData(RequisitionStatuses.Draft, false)]
    public void IsQuotable_AcceptsTheStatusesAnRfqCanQuote(string status, bool expected) =>
        Assert.Equal(expected, RequisitionStatuses.IsQuotable(status));
}
