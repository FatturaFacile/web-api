// <copyright file="PaymentReminderStores.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Reminders;

/// <summary>
/// The records a reminder reads and writes.
/// </summary>
/// <param name="Invoices">The sales invoices.</param>
/// <param name="Reminders">The reminders.</param>
/// <param name="Contacts">The customers.</param>
/// <param name="Tenants">The companies.</param>
public sealed record PaymentReminderStores(
    IRepository<Invoice> Invoices,
    IRepository<PaymentReminder> Reminders,
    IRepository<Contact> Contacts,
    IRepository<Tenant> Tenants);
