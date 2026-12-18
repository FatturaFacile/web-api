// <copyright file="UpsertBillingContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Creates the billing contract of a project, or updates it when the version read is still current.</summary>
public sealed record UpsertBillingContractCommand : ICommand<BillingContractDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the billing model.</summary>
    public Optional<string?> BillingModel { get; init; }

    /// <summary>Gets the fiscal jurisdiction: IT or CH.</summary>
    public Optional<string?> FiscalJurisdiction { get; init; }

    /// <summary>Gets the billing currency.</summary>
    public Optional<string?> CurrencyCode { get; init; }

    /// <summary>Gets the value of the contract.</summary>
    public Optional<decimal?> ContractTotalValue { get; init; }

    /// <summary>Gets the advance as a percentage.</summary>
    public Optional<decimal?> AdvancePaymentPercent { get; init; }

    /// <summary>Gets the advance as an amount.</summary>
    public Optional<decimal?> AdvancePaymentAmount { get; init; }

    /// <summary>Gets the guarantee retention percentage.</summary>
    public Optional<decimal?> RetentionGuaranteePercent { get; init; }

    /// <summary>Gets the retention release rule.</summary>
    public Optional<string?> RetentionReleaseRule { get; init; }

    /// <summary>Gets the end of the warranty.</summary>
    public Optional<DateOnly?> RetentionReleaseDate { get; init; }

    /// <summary>Gets the cap of the time and materials billing.</summary>
    public Optional<decimal?> CapAmount { get; init; }

    /// <summary>Gets the markup on recharged costs.</summary>
    public Optional<decimal?> MarkupPercent { get; init; }

    /// <summary>Gets the rate card.</summary>
    public Optional<Guid?> RateCardId { get; init; }

    /// <summary>Gets the hours of the prepaid retainer.</summary>
    public Optional<decimal?> PrepaidHoursAllowance { get; init; }

    /// <summary>Gets the amount of the prepaid retainer.</summary>
    public Optional<decimal?> PrepaidAmountAllowance { get; init; }

    /// <summary>Gets the low balance alert threshold.</summary>
    public Optional<decimal?> LowBalanceAlertThresholdPercent { get; init; }

    /// <summary>Gets the CIG.</summary>
    public Optional<string?> Cig { get; init; }

    /// <summary>Gets the CUP.</summary>
    public Optional<string?> Cup { get; init; }

    /// <summary>Gets the contract reference.</summary>
    public Optional<string?> ContractReference { get; init; }

    /// <summary>Gets the date of the contract.</summary>
    public Optional<DateOnly?> ContractDate { get; init; }

    /// <summary>Gets the version read; required to update an existing contract.</summary>
    public Optional<int?> ExpectedVersion { get; init; }
}
