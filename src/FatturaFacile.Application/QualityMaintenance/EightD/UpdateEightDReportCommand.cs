// <copyright file="UpdateEightDReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Changes the header of an active 8D report.</summary>
public sealed record UpdateEightDReportCommand : EightDHeaderFields, ICommand<EightDDto>, ITransactionalRequest
{
    /// <summary>Gets the report.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the origin, which cannot be changed.</summary>
    public Optional<string?> Origin { get; init; }

    /// <summary>Gets the non-conformities.</summary>
    public Optional<IReadOnlyList<Guid>?> NcrIds { get; init; }
}
