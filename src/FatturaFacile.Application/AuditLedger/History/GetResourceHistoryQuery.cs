// <copyright file="GetResourceHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AuditLedger.History;

/// <summary>
/// Reads the history of one record (an invoice, a contact, a payment, a user): every change recorded for it, newest first, at most
/// <see cref="GetResourceHistoryQueryHandler.Limit"/> entries. The member needs read access to the module of the record type.
/// </summary>
/// <param name="ResourceType">The record type.</param>
/// <param name="ResourceId">The record id.</param>
public sealed record GetResourceHistoryQuery(string ResourceType, string ResourceId) : IQuery<IReadOnlyList<ResourceHistoryItemDto>>;
