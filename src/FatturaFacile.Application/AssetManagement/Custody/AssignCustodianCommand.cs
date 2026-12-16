// <copyright file="AssignCustodianCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Custody;

/// <summary>Gives an asset to a member of the company; the previous custody is returned (Laravel "AssignCustodianRequest").</summary>
public sealed record AssignCustodianCommand : ICommand<AssetCustodianDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the new custodian, a member of the company.</summary>
    public Optional<Guid?> CustodianUserId { get; init; }

    /// <summary>Gets the department (up to 100 characters).</summary>
    public Optional<string?> Department { get; init; }
}
