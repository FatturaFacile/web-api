// <copyright file="SecondWeighingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Takes the second weighing of a ticket and closes it.
/// </summary>
public sealed record SecondWeighingCommand : ICommand<WeighbridgeTicketDto>, ITransactionalRequest, IWeighbridgeWeighingBody
{
    /// <summary>Gets the ticket.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets whether the tare stored on the vehicle card is the second weight.</summary>
    public Optional<bool?> UseStoredTare { get; init; }

    /// <inheritdoc />
    public Optional<decimal?> WeightKg { get; init; }

    /// <inheritdoc />
    public Optional<Guid?> ReadingId { get; init; }
}
