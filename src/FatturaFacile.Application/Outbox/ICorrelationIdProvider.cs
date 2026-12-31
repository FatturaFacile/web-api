// <copyright file="ICorrelationIdProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox;

/// <summary>Gives the correlation id of the current operation, stored with every event it raises.</summary>
public interface ICorrelationIdProvider
{
    /// <summary>Gets the correlation id, or <see langword="null"/> outside a traced operation.</summary>
    public string? CorrelationId { get; }
}
