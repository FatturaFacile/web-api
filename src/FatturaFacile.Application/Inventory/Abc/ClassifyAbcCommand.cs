// <copyright file="ClassifyAbcCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Classifies the active stock items on demand (ABC analysis) and applies the classes to them. Only a manager may do it.
/// </summary>
public sealed record ClassifyAbcCommand : ICommand<IReadOnlyList<AbcRow>>, ITransactionalRequest
{
    /// <summary>
    /// The default share of class A when the request has none (percent).
    /// </summary>
    public const decimal DefaultAShare = 80m;

    /// <summary>
    /// The default share of classes A and B when the request has none (percent).
    /// </summary>
    public const decimal DefaultBShare = 95m;

    /// <summary>
    /// Gets the length of the consumption period in days (1 to 3650, required).
    /// </summary>
    public Optional<int?> PeriodDays { get; init; }

    /// <summary>
    /// Gets the share of class A in percent (more than 0 and less than 100).
    /// </summary>
    public Optional<decimal?> AShare { get; init; }

    /// <summary>
    /// Gets the share of classes A and B in percent (more than 0 and at most 100).
    /// </summary>
    public Optional<decimal?> BShare { get; init; }
}
