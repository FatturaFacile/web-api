// <copyright file="ReverseImpairmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Reverses the impairment of an asset up to its new recoverable amount (Laravel "ReverseImpairmentRequest").</summary>
public sealed record ReverseImpairmentCommand : ICommand<AssetValuationDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the new recoverable amount (two decimals).</summary>
    public Optional<decimal?> RecoverableAmount { get; init; }

    /// <summary>Gets the reason (up to 2000 characters).</summary>
    public Optional<string?> Reason { get; init; }
}
