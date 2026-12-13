// <copyright file="ListSddPreNotificationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Lists the advance notices, latest first.</summary>
/// <param name="MandateId">The mandate to keep.</param>
public sealed record ListSddPreNotificationsQuery(string? MandateId) : IQuery<IReadOnlyList<SddPreNotificationDto>>;
