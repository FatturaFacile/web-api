// <copyright file="ListRebateSettlementProposalsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Rebates;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Validates <see cref="ListRebateSettlementProposalsQuery"/> (the inline rules of the Laravel "SettlementProposalController::index").
/// </summary>
public sealed class ListRebateSettlementProposalsQueryValidator : AbstractValidator<ListRebateSettlementProposalsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListRebateSettlementProposalsQueryValidator"/> class.
    /// </summary>
    public ListRebateSettlementProposalsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.AgreementId) && !Guid.TryParse(query.AgreementId, out _))
            {
                ContractRules.Add(failures, "agreement_id", "The agreement id field must be a valid UUID.");
            }

            if (!string.IsNullOrEmpty(query.Status) && !RebateSettlementStatuses.All.Contains(query.Status, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "status", "The selected status is invalid.");
            }
        });
    }
}
