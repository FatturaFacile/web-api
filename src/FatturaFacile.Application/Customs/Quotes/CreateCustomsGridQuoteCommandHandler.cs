// <copyright file="CreateCustomsGridQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Customs.Tariffs;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>Handles <see cref="CreateCustomsGridQuoteCommand"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="grids">The tariff grids.</param>
/// <param name="tariffs">The rates of a grid.</param>
/// <param name="discounts">The discounts of the customers.</param>
/// <param name="writer">The storage of quotes.</param>
/// <param name="clock">The clock.</param>
public sealed class CreateCustomsGridQuoteCommandHandler(
    CustomsDossierStore dossiers,
    IRepository<CustomsTariffGrid> grids,
    CustomsTariffStore tariffs,
    IRepository<CustomsServiceDiscount> discounts,
    CustomsQuoteWriter writer,
    IDateTimeProvider clock)
    : IRequestHandler<CreateCustomsGridQuoteCommand, CustomsQuoteDto>
{
    /// <inheritdoc/>
    public Task<CustomsQuoteDto> Handle(CreateCustomsGridQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsQuoteDto> HandleCoreAsync(CreateCustomsGridQuoteCommand request, CancellationToken cancellationToken)
    {
        var dossier = await dossiers.RequireAsync(request.DossierId, cancellationToken).ConfigureAwait(false);
        var grid = await GridAsync(request.TariffGridId.Value, dossier, cancellationToken).ConfigureAwait(false);
        var rates = await tariffs.RatesAsync(grid.Id, cancellationToken).ConfigureAwait(false);
        var rate = CustomsFreightPricing.SelectRate(rates, dossier) ?? throw CustomsErrors.NoTariffRate();
        var customer = dossier.CustomerContactId;
        var service = dossier.ServiceType;
        var found = await discounts.ListAsync(d => d.ContactId == customer && d.ServiceType == service, cancellationToken).ConfigureAwait(false);
        var discount = found.Count == 0 ? 0m : found[0].DiscountPercent;

        var quote = new CustomsQuote
        {
            DossierId = dossier.Id,
            TariffGridId = grid.Id,
            DiscountPercent = discount,
            Currency = grid.Currency,
        };
        var line = new CustomsQuoteLine
        {
            Description = $"{grid.Name} ({rate.Basis})",
            Quantity = 1m,
            UnitPrice = CustomsFreightPricing.Price(rate, dossier, discount),
        };
        return await writer.WriteAsync(quote, [line], cancellationToken).ConfigureAwait(false);
    }

    private async Task<CustomsTariffGrid> GridAsync(Guid? requested, CustomsDossier dossier, CancellationToken cancellationToken)
    {
        var service = dossier.ServiceType;
        var candidates = await grids.ListAsync(g => g.ServiceType == service && g.IsActive, cancellationToken).ConfigureAwait(false);
        if (requested is { } id)
        {
            if (!await grids.AnyAsync(g => g.Id == id, cancellationToken).ConfigureAwait(false))
            {
                throw CustomsErrors.InvalidReference("tariff_grid_id");
            }

            candidates = [.. candidates.Where(g => g.Id == id)];
        }

        return CustomsFreightPricing.SelectGrid(candidates, dossier, DateOnly.FromDateTime(clock.UtcNow)) ?? throw CustomsErrors.NoValidTariffGrid();
    }
}
