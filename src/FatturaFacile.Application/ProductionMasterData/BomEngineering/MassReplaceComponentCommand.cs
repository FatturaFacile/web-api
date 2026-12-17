// <copyright file="MassReplaceComponentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Replaces a component across the released BOMs that use it.</summary>
public sealed record MassReplaceComponentCommand : ICommand<MassReplaceResultDto>, ITransactionalRequest
{
    /// <summary>Gets the replaced item.</summary>
    public Optional<Guid?> ObsoleteItemId { get; init; }

    /// <summary>Gets the substitute item.</summary>
    public Optional<Guid?> SubstituteItemId { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> EffectiveFrom { get; init; }

    /// <summary>Gets a value indicating whether only the report is wanted.</summary>
    public Optional<bool?> DryRun { get; init; }
}
