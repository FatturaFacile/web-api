// <copyright file="ListPaymentRemindersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Reminders;

/// <summary>
/// Lists the reminders of an invoice by level.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record ListPaymentRemindersQuery(Guid InvoiceId) : IQuery<IReadOnlyList<PaymentReminderDto>>;
