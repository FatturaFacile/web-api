// <copyright file="BillingContractDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>The billing contract of a project.</summary>
public sealed record BillingContractDto
{
    /// <summary>Gets the contract.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the billing model.</summary>
    public string BillingModel { get; init; } = string.Empty;

    /// <summary>Gets the fiscal jurisdiction.</summary>
    public string FiscalJurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the billing currency.</summary>
    public string CurrencyCode { get; init; } = string.Empty;

    /// <summary>Gets the value of the contract.</summary>
    public decimal ContractTotalValue { get; init; }

    /// <summary>Gets the advance as a percentage.</summary>
    public decimal AdvancePaymentPercent { get; init; }

    /// <summary>Gets the advance as an amount.</summary>
    public decimal AdvancePaymentAmount { get; init; }

    /// <summary>Gets the advance already recouped.</summary>
    public decimal AdvanceRecoupedAmount { get; init; }

    /// <summary>Gets the guarantee retention percentage.</summary>
    public decimal RetentionGuaranteePercent { get; init; }

    /// <summary>Gets the retention release rule.</summary>
    public string RetentionReleaseRule { get; init; } = string.Empty;

    /// <summary>Gets the end of the warranty.</summary>
    public DateOnly? RetentionReleaseDate { get; init; }

    /// <summary>Gets the cap of the time and materials billing.</summary>
    public decimal? CapAmount { get; init; }

    /// <summary>Gets the markup on recharged costs.</summary>
    public decimal MarkupPercent { get; init; }

    /// <summary>Gets the rate card.</summary>
    public Guid? RateCardId { get; init; }

    /// <summary>Gets the hours of the prepaid retainer.</summary>
    public decimal PrepaidHoursAllowance { get; init; }

    /// <summary>Gets the amount of the prepaid retainer.</summary>
    public decimal PrepaidAmountAllowance { get; init; }

    /// <summary>Gets the low balance alert threshold.</summary>
    public decimal LowBalanceAlertThresholdPercent { get; init; }

    /// <summary>Gets when the low balance alert of the retainer was raised.</summary>
    public DateTime? LowBalanceAlertedAt { get; init; }

    /// <summary>Gets the CIG.</summary>
    public string? Cig { get; init; }

    /// <summary>Gets the CUP.</summary>
    public string? Cup { get; init; }

    /// <summary>Gets the contract reference.</summary>
    public string? ContractReference { get; init; }

    /// <summary>Gets the date of the contract.</summary>
    public DateOnly? ContractDate { get; init; }

    /// <summary>Gets the life cycle status.</summary>
    public string BillingStatus { get; init; } = string.Empty;

    /// <summary>Gets the version to send back with an update.</summary>
    public int Version { get; init; }

    /// <summary>Describes a contract.</summary>
    /// <param name="contract">The contract.</param>
    /// <returns>The description.</returns>
    public static BillingContractDto From(PrjBillingContract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return new BillingContractDto
        {
            Id = contract.Id,
            ProjectId = contract.ProjectId,
            CustomerId = contract.CustomerId,
            BillingModel = contract.BillingModel,
            FiscalJurisdiction = contract.FiscalJurisdiction,
            CurrencyCode = contract.CurrencyCode,
            ContractTotalValue = contract.ContractTotalValue,
            AdvancePaymentPercent = contract.AdvancePaymentPercent,
            AdvancePaymentAmount = contract.AdvancePaymentAmount,
            AdvanceRecoupedAmount = contract.AdvanceRecoupedAmount,
            RetentionGuaranteePercent = contract.RetentionGuaranteePercent,
            RetentionReleaseRule = contract.RetentionReleaseRule,
            RetentionReleaseDate = contract.RetentionReleaseDate,
            CapAmount = contract.CapAmount,
            MarkupPercent = contract.MarkupPercent,
            RateCardId = contract.RateCardId,
            PrepaidHoursAllowance = contract.PrepaidHoursAllowance,
            PrepaidAmountAllowance = contract.PrepaidAmountAllowance,
            LowBalanceAlertThresholdPercent = contract.LowBalanceAlertThresholdPercent,
            LowBalanceAlertedAt = contract.LowBalanceAlertedAt,
            Cig = contract.Cig,
            Cup = contract.Cup,
            ContractReference = contract.ContractReference,
            ContractDate = contract.ContractDate,
            BillingStatus = contract.BillingStatus,
            Version = contract.Version,
        };
    }
}
