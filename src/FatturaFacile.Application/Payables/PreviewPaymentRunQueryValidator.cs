// <copyright file="PreviewPaymentRunQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the preview of a payment run.
/// </summary>
/// <param name="contacts">The suppliers (tenant scoped).</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class PreviewPaymentRunQueryValidator(IRepository<Contact> contacts, ITenantCalendar calendar)
    : PaymentRunCriteriaValidator<PreviewPaymentRunQuery>(q => q.Criteria, contacts, calendar);
