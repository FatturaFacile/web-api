// <copyright file="CreateAbcRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Runs the ABC classification and stores it as a run; the classes are applied to the stock items unless "apply" is false.
/// The settings left out come from the counting policy of the tenant. Only a manager may do it.
/// </summary>
public sealed record CreateAbcRunCommand : ICommand<AbcRunDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the length of the consumption period in days (1 to 3660).
    /// </summary>
    public Optional<int?> PeriodDays { get; init; }

    /// <summary>
    /// Gets the share of class A in percent (more than 0 and less than 100).
    /// </summary>
    public Optional<decimal?> AShare { get; init; }

    /// <summary>
    /// Gets the share of classes A and B in percent (more than 0, at most 100 and more than the share of class A).
    /// </summary>
    public Optional<decimal?> BShare { get; init; }

    /// <summary>
    /// Gets the warehouse to limit the run to.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets a value indicating whether the classes are applied to the stock items (true by default).
    /// </summary>
    public Optional<bool?> Apply { get; init; }
}
