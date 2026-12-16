// <copyright file="TransferAssetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Moves an asset to another location, custodian, project or cost center (Laravel "TransferAssetRequest").</summary>
public sealed record TransferAssetCommand : ICommand<AssetTransferDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the new location; required when no custodian, project or cost center is sent.</summary>
    public Optional<Guid?> ToLocationId { get; init; }

    /// <summary>Gets the new custodian, a member of the company.</summary>
    public Optional<Guid?> ToCustodianId { get; init; }

    /// <summary>Gets the new project.</summary>
    public Optional<Guid?> ToProjectId { get; init; }

    /// <summary>Gets the new cost center.</summary>
    public Optional<Guid?> ToCostCenterId { get; init; }

    /// <summary>Gets the date of the transfer; today when left out.</summary>
    public Optional<DateOnly?> TransferDate { get; init; }

    /// <summary>Gets the reason (up to 1000 characters).</summary>
    public Optional<string?> Reason { get; init; }
}
