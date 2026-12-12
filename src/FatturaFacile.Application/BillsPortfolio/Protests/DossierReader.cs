// <copyright file="DossierReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>Turns protest cases into their answers, with their effect and customer.</summary>
/// <param name="dossiers">The cases.</param>
/// <param name="effects">The effects.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DossierReader(IRepository<ProtestDossier> dossiers, IRepository<PortfolioEffect> effects, IRepository<Contact> contacts, IMapper mapper)
{
    /// <summary>Maps cases.</summary>
    /// <param name="rows">The cases.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers, in the same order.</returns>
    public Task<IReadOnlyList<DossierDto>> PresentAsync(IReadOnlyList<ProtestDossier> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    /// <summary>Reads one case.</summary>
    /// <param name="id">The case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The case does not exist.</exception>
    public async Task<DossierDto> DetailAsync(Guid id, CancellationToken cancellationToken)
    {
        var dossier = await dossiers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.DossierNotFound();
        return (await PresentAsync([dossier], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<IReadOnlyList<DossierDto>> PresentCoreAsync(IReadOnlyList<ProtestDossier> rows, CancellationToken cancellationToken)
    {
        var effectIds = rows.Select(d => d.PortfolioEffectId).Distinct().ToList();
        var found = (await effects.ListAsync(e => effectIds.Contains(e.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(e => e.Id);
        var customerIds = rows.Select(d => d.CustomerId).OfType<Guid>().Distinct().ToList();
        var names = (await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.DisplayName);
        return
        [
            .. rows.Select(d => mapper.Map<DossierDto>(d) with
            {
                Effect = found.TryGetValue(d.PortfolioEffectId, out var effect) ? mapper.Map<DossierEffectDto>(effect) : null,
                CustomerName = d.CustomerId is { } customer ? names.GetValueOrDefault(customer) : null,
            }),
        ];
    }
}
