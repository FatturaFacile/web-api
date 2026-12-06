// <copyright file="SaveDimensionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Dimensions;

/// <summary>
/// Creates or changes a cost center or a profit center (Laravel "DimensionController@storeCostCenter", "@updateCostCenter" and the
/// profit center twins): the code and the name are required on a creation and only checked when sent on a change.
/// </summary>
/// <param name="Kind">The kind of dimension.</param>
/// <param name="Id">The center to change, or <see langword="null"/> to create one.</param>
public sealed record SaveDimensionCommand(DimensionKind Kind, Guid? Id = null) : ICommand<DimensionDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the code.
    /// </summary>
    public Optional<string?> Code { get; init; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the active flag; a new center is active unless this says otherwise.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }
}
