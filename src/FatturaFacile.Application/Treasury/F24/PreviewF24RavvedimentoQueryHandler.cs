// <copyright file="PreviewF24RavvedimentoQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="PreviewF24RavvedimentoQuery"/>.</summary>
public sealed class PreviewF24RavvedimentoQueryHandler : IRequestHandler<PreviewF24RavvedimentoQuery, F24RavvedimentoDto>
{
    private const decimal DefaultLegalInterestPercent = 2.50m;

    /// <inheritdoc/>
    public Task<F24RavvedimentoDto> Handle(PreviewF24RavvedimentoQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(Compute(request));
    }

    private static F24RavvedimentoDto Compute(PreviewF24RavvedimentoQuery request)
    {
        var percent = request.LegalInterestPercent.Value ?? DefaultLegalInterestPercent;
        var tax = new F24DraftLineDto(
            request.Section.Value!,
            request.TaxCode.Value!,
            InstitutionCode: null,
            ReferenceNumber: null,
            request.Installment.Value,
            ReferencePeriod: null,
            ReferencePeriodTo: null,
            request.ReferenceYear.Value,
            Math.Round(request.Amount.Value!.Value, 2, MidpointRounding.ToZero),
            0m,
            F24LineKinds.Tax,
            SourceType: null,
            SourceId: null,
            string.Empty);
        return new F24RavvedimentoDto(percent, F24RavvedimentoCalculator.Lines(tax, request.DueDate.Value!.Value, request.PaymentDate.Value!.Value, percent));
    }
}
