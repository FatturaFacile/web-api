// <copyright file="GetWaiverPageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// Handles <see cref="GetWaiverPageQuery"/>: the legal text is taken from the database in the language asked for, else in English,
/// else in Italian, and a text published by the company wins over the standard one.
/// </summary>
/// <param name="access">Opens the booking of the link.</param>
/// <param name="settings">The parameters of the park.</param>
/// <param name="templates">The legal texts.</param>
/// <param name="waivers">The signed waivers.</param>
public sealed class GetWaiverPageQueryHandler(
    WaiverAccess access,
    ParkSettingsReader settings,
    IRepository<WaiverTemplate> templates,
    IRepository<SafetyWaiver> waivers) : IRequestHandler<GetWaiverPageQuery, WaiverPageDto>
{
    /// <inheritdoc/>
    public Task<WaiverPageDto> Handle(GetWaiverPageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static WaiverTemplate? Pick(IReadOnlyList<WaiverTemplate> rows, string locale)
    {
        foreach (var wanted in new[] { locale, "en", WaiverLocales.Fallback })
        {
            var matching = rows.Where(r => string.Equals(r.Locale, wanted, StringComparison.Ordinal)).ToList();
            if (matching.Count > 0)
            {
                return matching.FirstOrDefault(r => r.TenantId is not null) ?? matching[0];
            }
        }

        return rows.FirstOrDefault();
    }

    private async Task<WaiverPageDto> HandleCoreAsync(GetWaiverPageQuery query, CancellationToken cancellationToken)
    {
        var ticket = await access.OpenAsync(query.Token, cancellationToken).ConfigureAwait(false);
        var locale = WaiverLocales.Resolve(query.Locale);
        var version = (await settings.GetAsync(cancellationToken).ConfigureAwait(false)).WaiverVersionId;
        var rows = await templates.ListAsync(t => t.VersionId == version, cancellationToken).ConfigureAwait(false);
        var template = Pick([.. rows.OrderBy(r => r.Locale, StringComparer.Ordinal).ThenBy(r => r.CreatedAt).ThenBy(r => r.Id)], locale);
        var ticketId = ticket.Id;
        var isSigned = await waivers.AnyAsync(w => w.TicketId == ticketId, cancellationToken).ConfigureAwait(false);
        return new WaiverPageDto(
            new WaiverTicketDto(ticket.BookingCode, ticket.SlotDate, ticket.StartTime, ticket.EndTime, ticket.Headcount),
            isSigned,
            new WaiverTextDto(
                version,
                template?.Locale ?? locale,
                new WaiverTemplateDto(template?.Title ?? string.Empty, template?.Paragraphs ?? [], template?.Rules ?? [])),
            [.. AdventureParksDefaults.SizeTable.Select(r => new WaiverSizeDto(r.Size, r.MinHeightCm, r.MaxHeightCm, r.MinWeightKg, r.MaxWeightKg))],
            ticket.PublicToken);
    }
}
