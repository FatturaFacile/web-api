// <copyright file="SavePayrollAgreementLevelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SavePayrollAgreementLevelCommand"/>.</summary>
/// <param name="levels">The levels.</param>
/// <param name="finder">The agreement finder.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SavePayrollAgreementLevelCommandHandler(IRepository<PayrollCollectiveAgreementLevel> levels, PayrollAgreements finder, ITenantProvider tenant, IMapper mapper)
    : IRequestHandler<SavePayrollAgreementLevelCommand, PayrollCollectiveAgreementLevelDto>
{
    /// <inheritdoc/>
    public Task<PayrollCollectiveAgreementLevelDto> Handle(SavePayrollAgreementLevelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollCollectiveAgreementLevelDto> HandleCoreAsync(SavePayrollAgreementLevelCommand request, CancellationToken cancellationToken)
    {
        var agreement = await finder.RequireOwnedAsync(request.AgreementId, cancellationToken).ConfigureAwait(false);
        PayrollCollectiveAgreementLevel? existing = null;
        if (request.LevelId is { } levelId)
        {
            existing = (await levels.ListAsync(l => l.Id == levelId && l.AgreementId == agreement.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
                ?? throw PayrollErrors.AgreementLevelNotFound();
        }

        var code = request.Level.Value!;
        var selfId = existing?.Id ?? Guid.Empty;
        if (await levels.AnyAsync(l => l.AgreementId == agreement.Id && l.Level == code && l.Id != selfId, cancellationToken).ConfigureAwait(false))
        {
            throw PayrollErrors.AgreementLevelTaken();
        }

        var row = existing ?? new PayrollCollectiveAgreementLevel { AgreementId = agreement.Id };
        row.Level = code;
        row.MonthlyMinimum = request.MonthlyMinimum.Value!.Value;
        if (request.Description.HasValue)
        {
            row.Description = request.Description.Value;
        }

        if (existing is null)
        {
            row.AssignTenant(tenant.TenantId);
            await levels.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            levels.Update(row);
        }

        return mapper.Map<PayrollCollectiveAgreementLevelDto>(row);
    }
}
