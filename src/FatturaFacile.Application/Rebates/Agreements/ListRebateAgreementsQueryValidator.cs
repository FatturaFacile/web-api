// <copyright file="ListRebateAgreementsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Rebates;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Validates <see cref="ListRebateAgreementsQuery"/> (the inline rules of the Laravel "AgreementController::index").
/// </summary>
public sealed class ListRebateAgreementsQueryValidator : AbstractValidator<ListRebateAgreementsQuery>
{
    private const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListRebateAgreementsQueryValidator"/> class.
    /// </summary>
    public ListRebateAgreementsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.Direction) && !RebateDirections.All.Contains(query.Direction, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "direction", "The selected direction is invalid.");
            }

            if (!string.IsNullOrEmpty(query.Status) && !RebateAgreementStatuses.All.Contains(query.Status, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "status", "The selected status is invalid.");
            }

            if (!string.IsNullOrEmpty(query.ContactId) && !Guid.TryParse(query.ContactId, out _))
            {
                ContractRules.Add(failures, "contact_id", "The contact id field must be a valid UUID.");
            }

            if (query.Search is { Length: > SearchMaxLength })
            {
                ContractRules.Add(failures, "search", "The search field must not be greater than 100 characters.");
            }
        });
    }
}
