// <copyright file="SupplierContractApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Copies the fields that were sent in a request onto a contract (shared by the registration and the update). An explicit
/// null on a column that always has a value resets it to its default.
/// </summary>
public static class SupplierContractApplier
{
    /// <summary>
    /// Applies the fields of the input that are present.
    /// </summary>
    /// <param name="contract">The contract.</param>
    /// <param name="input">The request fields.</param>
    public static void Apply(SupplierContract contract, SupplierContractInput input)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(input);
        if (input.ContractNumber.HasValue)
        {
            contract.SetContractNumber(ProcurementInputs.Text(input.ContractNumber.Value)!);
        }

        if (input.Title.HasValue)
        {
            contract.SetTitle(ProcurementInputs.Text(input.Title.Value)!);
        }

        if (input.ContractType.HasValue)
        {
            contract.SetContractType(ProcurementInputs.Text(input.ContractType.Value)!);
        }

        if (input.StartsAt.HasValue || input.EndsAt.HasValue)
        {
            contract.SetPeriod(input.StartsAt.Value ?? contract.StartsAt, input.EndsAt.Value ?? contract.EndsAt);
        }

        ApplyAmounts(contract, input);
        ApplyTerms(contract, input);
        if (input.Status.HasValue)
        {
            contract.ChangeStatus(ProcurementInputs.Text(input.Status.Value) ?? SupplierContractStatuses.Draft);
        }
    }

    private static void ApplyAmounts(SupplierContract contract, SupplierContractInput input)
    {
        if (input.TotalCommittedAmount.HasValue || input.ConsumedAmount.HasValue || input.MinimumSpendAmount.HasValue)
        {
            contract.SetAmounts(
                input.TotalCommittedAmount.HasValue ? input.TotalCommittedAmount.Value ?? 0m : contract.TotalCommittedAmount,
                input.ConsumedAmount.HasValue ? input.ConsumedAmount.Value ?? 0m : contract.ConsumedAmount,
                input.MinimumSpendAmount.HasValue ? input.MinimumSpendAmount.Value : contract.MinimumSpendAmount);
        }

        if (input.AlertThresholdPercent.HasValue)
        {
            contract.SetAlertThreshold(input.AlertThresholdPercent.Value ?? SupplierContract.DefaultAlertThresholdPercent);
        }
    }

    private static void ApplyTerms(SupplierContract contract, SupplierContractInput input)
    {
        if (input.Currency.HasValue)
        {
            contract.SetCurrency(ProcurementInputs.Text(input.Currency.Value) ?? SupplierContract.DefaultCurrency);
        }

        if (input.PaymentTermsCode.HasValue || input.Incoterms.HasValue)
        {
            contract.SetTerms(
                input.PaymentTermsCode.HasValue ? ProcurementInputs.Text(input.PaymentTermsCode.Value) : contract.PaymentTermsCode,
                input.Incoterms.HasValue ? ProcurementInputs.Text(input.Incoterms.Value) : contract.Incoterms);
        }
    }
}
