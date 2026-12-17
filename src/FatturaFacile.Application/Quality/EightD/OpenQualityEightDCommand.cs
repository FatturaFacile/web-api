// <copyright file="OpenQualityEightDCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Opens an 8D investigation for one or more NCRs.</summary>
public sealed record OpenQualityEightDCommand : QualityEightDContent, ICommand<QualityEightDDto>, ITransactionalRequest
{
    /// <summary>Gets the investigated NCRs.</summary>
    public Optional<IReadOnlyList<Guid>?> NcrIds { get; init; }
}
