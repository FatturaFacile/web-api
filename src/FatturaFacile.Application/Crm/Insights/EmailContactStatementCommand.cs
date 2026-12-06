// <copyright file="EmailContactStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// E-mails the account statement of a contact ("POST /api/v1/crm/contacts/{id}/statement/email").
/// </summary>
/// <param name="ContactId">The contact identifier.</param>
/// <param name="AsOf">The last day included; today when <see langword="null"/>.</param>
/// <param name="To">The recipient; the e-mail address of the contact when <see langword="null"/>.</param>
public sealed record EmailContactStatementCommand(Guid ContactId, DateTime? AsOf = null, string? To = null) : ICommand<ContactStatementEmailDto>;
