// <copyright file="UpdateEightDActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Changes an open 8D action.</summary>
public sealed record UpdateEightDActionCommand : EightDActionFields, ICommand<EightDActionDto>, ITransactionalRequest
{
    /// <summary>Gets the action.</summary>
    public Guid ActionId { get; init; }

    /// <summary>Gets the new status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the discipline, which cannot be changed.</summary>
    public Optional<int?> Discipline { get; init; }

    /// <summary>Gets the type, which cannot be changed.</summary>
    public Optional<string?> Type { get; init; }
}
