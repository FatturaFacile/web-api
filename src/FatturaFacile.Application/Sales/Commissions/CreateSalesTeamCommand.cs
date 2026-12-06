// <copyright file="CreateSalesTeamCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Creates a sales team and puts representatives in it ("POST /api/v1/invoicing/sales-teams"); a manager only.
/// </summary>
public sealed record CreateSalesTeamCommand : ICommand<SalesTeamDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the team name (required, at most 120 characters).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the identifiers of the representatives to put in the team, as sent (each must be the identifier of a
    /// representative of the tenant).
    /// </summary>
    public Optional<IReadOnlyList<string>?> SalesRepresentativeIds { get; init; }
}
