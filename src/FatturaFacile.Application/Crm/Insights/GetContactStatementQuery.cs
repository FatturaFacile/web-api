// <copyright file="GetContactStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Gets the account statement of a contact ("GET /api/v1/crm/contacts/{id}/statement").
/// </summary>
/// <param name="ContactId">The contact identifier.</param>
/// <param name="AsOf">The last day included; today when <see langword="null"/>.</param>
/// <param name="To">The recipient address, validated as an e-mail address when supplied (shared form request).</param>
public sealed record GetContactStatementQuery(Guid ContactId, DateTime? AsOf = null, string? To = null) : IQuery<ContactStatementDto>;
