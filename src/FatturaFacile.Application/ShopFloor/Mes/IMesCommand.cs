// <copyright file="IMesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>A MES command: retried safely through its idempotency key.</summary>
public interface IMesCommand : ICommand<MesPhaseDto>, ITransactionalRequest
{
    /// <summary>Gets the idempotency key.</summary>
    public Optional<string?> IdempotencyKey { get; }

    /// <summary>Gets the phase version the operator saw.</summary>
    public Optional<int?> ExpectedVersion { get; }

    /// <summary>Gets the instant the operator acted.</summary>
    public Optional<DateTime?> OccurredAt { get; }
}
