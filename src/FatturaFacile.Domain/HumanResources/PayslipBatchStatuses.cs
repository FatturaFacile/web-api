// <copyright file="PayslipBatchStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>Statuses of a payslip batch.</summary>
public static class PayslipBatchStatuses
{
    /// <summary>Every page was delivered.</summary>
    public const string Completed = "completed";

    /// <summary>Some pages still need to be assigned by hand.</summary>
    public const string PartialReviewRequired = "partial_review_required";
}
