// <copyright file="SaveDriverMatrixCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Matrix;

/// <summary>Upserts the cells of a period.</summary>
public sealed record SaveDriverMatrixCommand : ICommand<IReadOnlyList<DriverMatrixCellDto>>, ITransactionalRequest
{
    /// <summary>Gets the year.</summary>
    public Optional<int?> PeriodYear { get; init; }

    /// <summary>Gets the month.</summary>
    public Optional<int?> PeriodMonth { get; init; }

    /// <summary>Gets the cells.</summary>
    public IReadOnlyList<DriverMatrixCellInput> Cells { get; init; } = [];
}
