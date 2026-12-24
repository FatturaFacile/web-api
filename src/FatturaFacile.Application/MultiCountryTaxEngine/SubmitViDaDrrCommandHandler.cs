// <copyright file="SubmitViDaDrrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.MultiCountryTaxEngine;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Handles <see cref="SubmitViDaDrrCommand"/>. The record is stored; nothing is sent to a tax authority.</summary>
/// <param name="resolver">The resolution.</param>
/// <param name="submissions">The records.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class SubmitViDaDrrCommandHandler(
    TaxRegimeResolver resolver,
    IRepository<ViDaDrrSubmission> submissions,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IDateTimeProvider clock)
    : IRequestHandler<SubmitViDaDrrCommand, ViDaDrrSubmissionDto>
{
    /// <summary>The status of a recorded submission.</summary>
    public const string Submitted = "SUBMITTED";

    /// <inheritdoc/>
    public Task<ViDaDrrSubmissionDto> Handle(SubmitViDaDrrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ViDaDrrSubmissionDto> HandleCoreAsync(SubmitViDaDrrCommand request, CancellationToken cancellationToken)
    {
        var resolution = await resolver.ResolveAsync(request, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var number = TaxSupplyDefaults.InvoiceNumber(request, now);
        var currency = TaxSupplyDefaults.Currency(request);
        var seller = request.SellerCountry!.ToUpperInvariant();
        var buyer = request.BuyerCountry!.ToUpperInvariant();
        var document = PeppolInvoiceXml.Build(number, request.IssueDate ?? DateOnly.FromDateTime(now), currency, resolution);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["schema_version"] = "ViDA-DRR-2028-1.0",
            ["reporting_timestamp"] = now,
            ["invoice_number"] = number,
            ["supply_date"] = resolution.SupplyDate,
            ["seller_country"] = seller,
            ["buyer_country"] = buyer,
            ["buyer_vat_number"] = request.BuyerVatNumber,
            ["regime"] = resolution.Regime,
            ["uncl5305_category_code"] = resolution.Uncl5305CategoryCode,
            ["vatex_code"] = resolution.VatexCode,
            ["taxable_amount"] = resolution.NetAmount,
            ["tax_amount"] = resolution.TaxAmount,
            ["currency_code"] = currency,
        };
        var row = new ViDaDrrSubmission
        {
            InvoiceId = request.InvoiceId,
            InvoiceNumber = number,
            SupplyDate = resolution.SupplyDate,
            SellerCountry = seller,
            BuyerCountry = buyer,
            BuyerVatNumber = request.BuyerVatNumber,
            Regime = resolution.Regime,
            TaxableAmount = resolution.NetAmount,
            TaxAmount = resolution.TaxAmount,
            CurrencyCode = currency,
            Uncl5305CategoryCode = resolution.Uncl5305CategoryCode,
            Status = Submitted,
            DrrPayload = JsonSerializer.Serialize(payload),
            En16931XmlHash = document.Sha256Hash,
            SubmittedAt = now,
        };
        await submissions.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ViDaDrrSubmissionDto>(row);
    }
}
