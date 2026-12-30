// <copyright file="VatExtractionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Extracts goods from an IVA warehouse and issues the TD22 or TD23 self-invoice, or previews it without writing.
/// </summary>
/// <param name="Preview">Whether nothing is written.</param>
/// <param name="AuthorizationId">The IVA warehouse.</param>
/// <param name="MovementType">The extraction type.</param>
/// <param name="MovementDate">The date.</param>
/// <param name="ProductId">The product.</param>
/// <param name="LotReference">The lot reference.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="BaseGoodsValue">The value of the goods.</param>
/// <param name="StorageAndProcessingServicesValue">The value of the services rendered in the warehouse.</param>
/// <param name="VatRatePercent">The VAT rate; 22 when absent, none with a letter of intent.</param>
/// <param name="F24PaymentReference">The F24 reference of a TD23.</param>
/// <param name="F24PaymentDate">The F24 date of a TD23.</param>
/// <param name="DeclarationOfIntentId">The declaration of intent.</param>
/// <param name="SelfContactId">The contact of the company; found by VAT number when absent.</param>
/// <param name="Notes">The notes.</param>
public sealed record VatExtractionCommand(
    bool Preview,
    Guid? AuthorizationId,
    string? MovementType,
    DateOnly? MovementDate,
    Guid? ProductId,
    string? LotReference,
    decimal? Quantity,
    decimal? BaseGoodsValue,
    decimal? StorageAndProcessingServicesValue,
    decimal? VatRatePercent,
    string? F24PaymentReference,
    DateOnly? F24PaymentDate,
    Guid? DeclarationOfIntentId,
    Guid? SelfContactId,
    string? Notes) : IRequest<VatExtractionResultDto>, ITransactionalRequest;
