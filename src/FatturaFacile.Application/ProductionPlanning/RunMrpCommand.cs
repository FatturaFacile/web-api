// <copyright file="RunMrpCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Runs MRP over a horizon.</summary>
public sealed record RunMrpCommand : ICommand<MrpRunDto>, ITransactionalRequest
{
    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> HorizonStartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> HorizonEndDate { get; init; }

    /// <summary>Gets the run type.</summary>
    public Optional<string?> RunType { get; init; }

    /// <summary>Gets the planned items; all active items when empty.</summary>
    public Optional<IReadOnlyList<string>?> ItemIds { get; init; }
}
