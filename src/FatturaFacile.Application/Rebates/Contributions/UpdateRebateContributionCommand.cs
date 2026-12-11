// <copyright file="UpdateRebateContributionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Contributions;

/// <summary>
/// Changes a planned contribution ("PUT /api/v1/rebates/contributions/{id}"); a field that is not sent stays as it is.
/// </summary>
/// <param name="ContributionId">The contribution.</param>
public sealed record UpdateRebateContributionCommand(Guid ContributionId) : ICommand<RebateContributionDto>, ITransactionalRequest
{
    /// <summary>Gets the kind.</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the due date.</summary>
    public Optional<DateOnly?> DueOn { get; init; }
}
