// <copyright file="GenerateDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DebtCollection;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Handles <see cref="GenerateDossierCommand"/>.</summary>
/// <param name="selector">The selector of the overdue items.</param>
/// <param name="claimBuilder">The builder of the claims.</param>
/// <param name="writer">The dossier writer.</param>
/// <param name="reader">The dossier reader.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GenerateDossierCommandHandler(OverdueSelector selector, DossierClaimBuilder claimBuilder, DossierWriter writer, DunningDossierReader reader, ITenantCalendar calendar)
    : IRequestHandler<GenerateDossierCommand, DossierDto>
{
    private const string DefaultLocale = "de";

    /// <inheritdoc/>
    public Task<DossierDto> Handle(GenerateDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDto> HandleCoreAsync(GenerateDossierCommand request, CancellationToken cancellationToken)
    {
        var asOf = request.AsOf.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var selection = await selector
            .SelectAsync(request.CustomerId.Value!.Value, ClmValidation.ParseUuids(request.ReceivableItemIds.Value), asOf, DebtJurisdictions.Switzerland, cancellationToken)
            .ConfigureAwait(false);
        var (policy, claims) = await claimBuilder.BuildAsync(selection, asOf, cancellationToken).ConfigureAwait(false);
        var locale = request.Locale.Value ?? DefaultLocale;
        var dossier = await writer.CreateAsync(selection, policy, claims, request.OfficeId.Value, locale, asOf, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
