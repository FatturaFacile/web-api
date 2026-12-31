// <copyright file="VatDepotExtractionEmittedNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Goods were extracted from an IVA warehouse and the self-invoice was created.
/// </summary>
/// <param name="RegisterEntryId">The register row.</param>
/// <param name="AuthorizationId">The authorization.</param>
/// <param name="SelfInvoiceId">The self-invoice.</param>
/// <param name="DocumentType">The SdI document type.</param>
/// <param name="VatAmount">The VAT.</param>
public sealed record VatDepotExtractionEmittedNotification(Guid RegisterEntryId, Guid AuthorizationId, Guid SelfInvoiceId, string DocumentType, decimal VatAmount) : INotification;
