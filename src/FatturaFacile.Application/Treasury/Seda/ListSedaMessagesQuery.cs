// <copyright file="ListSedaMessagesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>Lists the SEDA messages, latest first.</summary>
/// <param name="MandateId">The mandate to keep.</param>
public sealed record ListSedaMessagesQuery(string? MandateId) : IQuery<IReadOnlyList<SedaMessageDto>>;
