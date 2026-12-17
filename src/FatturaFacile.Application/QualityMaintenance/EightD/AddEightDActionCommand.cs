// <copyright file="AddEightDActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Adds a containment, corrective or preventive action.</summary>
public sealed record AddEightDActionCommand : EightDActionFields, ICommand<EightDActionDto>, ITransactionalRequest
{
    /// <summary>Gets the discipline.</summary>
    public Optional<int?> Discipline { get; init; }

    /// <summary>Gets the type.</summary>
    public Optional<string?> Type { get; init; }
}
