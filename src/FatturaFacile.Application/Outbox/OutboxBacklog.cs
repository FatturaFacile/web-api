// <copyright file="OutboxBacklog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox;

/// <summary>The messages of every tenant that are not delivered.</summary>
/// <param name="Pending">Never attempted.</param>
/// <param name="Failed">Waiting for a retry.</param>
/// <param name="DeadLettered">Waiting for an administrator.</param>
public sealed record OutboxBacklog(int Pending, int Failed, int DeadLettered);
