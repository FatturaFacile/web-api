// <copyright file="ItalianVatPlafondExceededNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// The purchases without VAT exceed the plafond of the habitual exporter (Laravel event "PlafondExceeded"). Handlers must be
/// idempotent on the mode and period key: a second evaluation of the same period raises the same notification.
/// </summary>
/// <param name="TenantId">The tenant.</param>
/// <param name="Assessment">The assessment that exceeds the plafond.</param>
public sealed record ItalianVatPlafondExceededNotification(Guid? TenantId, ItalianVatExporterPlafondDto Assessment) : INotification;
