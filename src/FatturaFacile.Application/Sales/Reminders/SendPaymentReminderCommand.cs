// <copyright file="SendPaymentReminderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Reminders;

/// <summary>
/// Queues the next reminder of an invoice by hand, whatever the grace days and the interval.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record SendPaymentReminderCommand(Guid InvoiceId) : ICommand<PaymentReminderDto>;
