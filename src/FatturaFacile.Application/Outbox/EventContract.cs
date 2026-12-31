// <copyright file="EventContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox;

/// <summary>Binds a version of an event type to the class that carries it.</summary>
/// <param name="EventType">The event type.</param>
/// <param name="Version">The contract version.</param>
/// <param name="ClrType">The contract class.</param>
public sealed record EventContract(string EventType, int Version, Type ClrType);
