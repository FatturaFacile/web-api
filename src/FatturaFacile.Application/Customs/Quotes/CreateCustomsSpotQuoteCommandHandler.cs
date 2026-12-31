// <copyright file="CreateCustomsSpotQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Domain.Customs;
using MediatR;

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>Handles <see cref="CreateCustomsSpotQuoteCommand"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="writer">The storage of quotes.</param>
public sealed class CreateCustomsSpotQuoteCommandHandler(CustomsDossierStore dossiers, CustomsQuoteWriter writer)
    : IRequestHandler<CreateCustomsSpotQuoteCommand, CustomsQuoteDto>
{
    /// <inheritdoc/>
    public Task<CustomsQuoteDto> Handle(CreateCustomsSpotQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsQuoteDto> HandleCoreAsync(CreateCustomsSpotQuoteCommand request, CancellationToken cancellationToken)
    {
        var dossier = await dossiers.RequireAsync(request.DossierId, cancellationToken).ConfigureAwait(false);
        var quote = new CustomsQuote
        {
            DossierId = dossier.Id,
            IsSpot = true,
            Currency = dossier.Currency,
            ValidUntil = request.ValidUntil.Value,
        };
        var lines = request.Lines.Value!.Select(l => new CustomsQuoteLine
        {
            Description = l.Description!,
            Quantity = Math.Round(l.Quantity!.Value, 3, MidpointRounding.AwayFromZero),
            UnitPrice = Math.Round(l.UnitPrice!.Value, 4, MidpointRounding.AwayFromZero),
        }).ToList();
        return await writer.WriteAsync(quote, lines, cancellationToken).ConfigureAwait(false);
    }
}
