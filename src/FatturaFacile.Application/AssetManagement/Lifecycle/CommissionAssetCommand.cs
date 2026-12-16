// <copyright file="CommissionAssetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Puts a capitalized asset in service (Laravel "CommissionAssetRequest").</summary>
public sealed record CommissionAssetCommand : ICommand<ManagedAssetDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the commissioning date; today when left out.</summary>
    public Optional<DateOnly?> CommissioningDate { get; init; }
}
