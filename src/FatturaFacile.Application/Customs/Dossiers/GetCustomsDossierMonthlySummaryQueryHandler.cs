// <copyright file="GetCustomsDossierMonthlySummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="GetCustomsDossierMonthlySummaryQuery"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="charges">The charges.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="gate">Who may see costs and results.</param>
public sealed class GetCustomsDossierMonthlySummaryQueryHandler(IRepository<CustomsDossier> dossiers, IRepository<CustomsDossierCharge> charges, IRepository<Contact> contacts, CustomsProfitabilityGate gate)
    : IRequestHandler<GetCustomsDossierMonthlySummaryQuery, CustomsMonthlySummaryDto>
{
    /// <inheritdoc/>
    public Task<CustomsMonthlySummaryDto> Handle(GetCustomsDossierMonthlySummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsMonthlySummaryDto> HandleCoreAsync(GetCustomsDossierMonthlySummaryQuery request, CancellationToken cancellationToken)
    {
        var (contact, year, month) = (request.ContactId!.Value, request.Year!.Value, request.Month!.Value);
        if (!await contacts.AnyAsync(c => c.Id == contact, cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.InvalidReference("contact_id");
        }

        var from = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var to = from.AddMonths(1);
        var found = await dossiers
            .ListAsync(d => d.CustomerContactId == contact && d.CreatedAt >= from && d.CreatedAt < to, cancellationToken)
            .ConfigureAwait(false);
        var ids = found.Select(d => d.Id).ToList();
        var all = await charges.ListAsync(c => ids.Contains(c.DossierId), cancellationToken).ConfigureAwait(false);
        var byDossier = all.ToLookup(c => c.DossierId);
        var withCosts = await gate.IsAllowedAsync(cancellationToken).ConfigureAwait(false);
        var rows = new List<CustomsMonthlySummaryRowDto>();
        var total = 0m;
        foreach (var dossier in found.OrderBy(d => d.DossierNumber, StringComparer.Ordinal))
        {
            var profit = CustomsDossierCalculator.Profitability(dossier.Currency, [.. byDossier[dossier.Id]]);
            total += profit.Revenue;
            rows.Add(new CustomsMonthlySummaryRowDto(
                dossier.DossierNumber,
                dossier.Status,
                dossier.Currency,
                profit.Revenue,
                withCosts ? profit.DirectCosts : null,
                withCosts ? profit.Result : null));
        }

        return new CustomsMonthlySummaryDto(contact, year, month, CustomsDossierCalculator.Round(total), rows);
    }
}
