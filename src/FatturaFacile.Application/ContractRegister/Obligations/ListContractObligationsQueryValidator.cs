// <copyright file="ListContractObligationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.ContractRegister;
using FluentValidation;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// Validates <see cref="ListContractObligationsQuery"/> (the inline rules of the legacy "ContractObligationController::index").
/// </summary>
public sealed class ListContractObligationsQueryValidator : AbstractValidator<ListContractObligationsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListContractObligationsQueryValidator"/> class.
    /// </summary>
    public ListContractObligationsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            var filter = query.Filter;
            OneOf(failures, "contract_kind", filter.ContractKind, ContractKinds.All);
            Uuid(failures, "contract_id", filter.ContractId);
            OneOf(failures, "type", filter.Type, ContractObligationTypes.All);
            OneOf(failures, "status", filter.Status, ContractObligationStatuses.All);
            Uuid(failures, "owner_user_id", filter.OwnerUserId);
            DueWindow(failures, filter.DueWithinDays);
            if (!string.IsNullOrEmpty(filter.Overdue) && ContractObligationFilter.ParseSwitch(filter.Overdue) is null)
            {
                ContractRules.Add(failures, "overdue", "The overdue field must be true or false.");
            }
        });
    }

    private static void OneOf(ICollection<FluentValidation.Results.ValidationFailure> failures, string field, string? value, IReadOnlyList<string> allowed)
    {
        if (!string.IsNullOrEmpty(value) && !allowed.Contains(value, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }

    private static void Uuid(ICollection<FluentValidation.Results.ValidationFailure> failures, string field, string? value)
    {
        if (!string.IsNullOrEmpty(value) && !Guid.TryParse(value, out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid UUID.");
        }
    }

    private static void DueWindow(ICollection<FluentValidation.Results.ValidationFailure> failures, string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return;
        }

        if (!int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var days))
        {
            ContractRules.Add(failures, "due_within_days", "The due within days field must be an integer.");
        }
        else if (days < 0)
        {
            ContractRules.Add(failures, "due_within_days", "The due within days field must be at least 0.");
        }
        else if (days > ContractObligationFilter.MaxDueWithinDays)
        {
            ContractRules.Add(failures, "due_within_days", $"The due within days field must not be greater than {ContractObligationFilter.MaxDueWithinDays.ToString(CultureInfo.InvariantCulture)}.");
        }
    }
}
