// <copyright file="CreateRebateContributionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Contributions;

/// <summary>
/// Plans a contribution of the supplier on an agreement ("POST /api/v1/rebates/agreements/{id}/contributions"); the agreement must be a
/// draft or active.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record CreateRebateContributionCommand(Guid AgreementId) : ICommand<RebateContributionDto>, ITransactionalRequest
{
    /// <summary>Gets the kind ("marketing", "co_marketing" or "listing").</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the due date.</summary>
    public Optional<DateOnly?> DueOn { get; init; }
}
