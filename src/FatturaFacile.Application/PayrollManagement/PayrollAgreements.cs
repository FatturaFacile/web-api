// <copyright file="PayrollAgreements.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Finds the collective agreements and their levels, and maps them with their levels.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="levels">The levels.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PayrollAgreements(IRepository<PayrollCollectiveAgreement> agreements, IRepository<PayrollCollectiveAgreementLevel> levels, IMapper mapper)
{
    /// <summary>Finds an agreement the company can see.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreement found.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The agreement does not exist in the company.</exception>
    public async Task<PayrollCollectiveAgreement> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await agreements.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.AgreementNotFound();

    /// <summary>Finds an agreement the company owns: the shared rows are read only.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreement found.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The agreement does not exist in the company.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The agreement is shared by every company.</exception>
    public async Task<PayrollCollectiveAgreement> RequireOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        var agreement = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return agreement.TenantId is null ? throw PayrollErrors.SharedRowReadOnly() : agreement;
    }

    /// <summary>Maps an agreement with its levels.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data.</returns>
    public Task<PayrollCollectiveAgreementDto> WithLevelsAsync(PayrollCollectiveAgreement agreement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return WithLevelsCoreAsync(agreement, cancellationToken);
    }

    /// <summary>Loads every level and returns a function that maps an agreement with its levels.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The function.</returns>
    public async Task<Func<PayrollCollectiveAgreement, PayrollCollectiveAgreementDto>> LevelMapperAsync(CancellationToken cancellationToken)
    {
        var rows = await levels.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var byAgreement = rows.ToLookup(l => l.AgreementId);
        return agreement => Combine(agreement, [.. byAgreement[agreement.Id]]);
    }

    private async Task<PayrollCollectiveAgreementDto> WithLevelsCoreAsync(PayrollCollectiveAgreement agreement, CancellationToken cancellationToken)
    {
        var rows = await levels.ListAsync(l => l.AgreementId == agreement.Id, cancellationToken).ConfigureAwait(false);
        return Combine(agreement, rows);
    }

    private PayrollCollectiveAgreementDto Combine(PayrollCollectiveAgreement agreement, IReadOnlyList<PayrollCollectiveAgreementLevel> rows) =>
        mapper.Map<PayrollCollectiveAgreementDto>(agreement) with
        {
            Levels = [.. rows.OrderBy(l => l.Level, StringComparer.Ordinal).Select(mapper.Map<PayrollCollectiveAgreementLevelDto>)],
        };
}
