// <copyright file="OpenEightDReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Opens an 8D report from non-conformities or standalone.</summary>
public sealed record OpenEightDReportCommand : EightDHeaderFields, ICommand<EightDDto>, ITransactionalRequest
{
    /// <summary>Gets the origin.</summary>
    public Optional<string?> Origin { get; init; }

    /// <summary>Gets the non-conformities.</summary>
    public Optional<IReadOnlyList<Guid>?> NcrIds { get; init; }
}
