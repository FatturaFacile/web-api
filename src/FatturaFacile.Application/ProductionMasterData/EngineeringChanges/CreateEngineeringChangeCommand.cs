// <copyright file="CreateEngineeringChangeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.Boms;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Creates a draft engineering change on a released revision.</summary>
public sealed record CreateEngineeringChangeCommand : ICommand<EngineeringChangeDto>, ITransactionalRequest
{
    /// <summary>Gets the revision.</summary>
    public Optional<Guid?> BomId { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the kind of change.</summary>
    public Optional<string?> ChangeType { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }

    /// <summary>Gets the label of the new revision.</summary>
    public Optional<string?> NewRevision { get; init; }

    /// <summary>Gets the component changes.</summary>
    public Optional<IReadOnlyList<BomComponentInput>?> Components { get; init; }
}
