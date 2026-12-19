// <copyright file="SavePayrollLegalParametersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SavePayrollLegalParametersCommand"/>.</summary>
/// <param name="parameters">The legal parameters.</param>
/// <param name="tenant">The tenant provider.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SavePayrollLegalParametersCommandHandler(IRepository<PayrollLegalParameter> parameters, ITenantProvider tenant, IMapper mapper)
    : IRequestHandler<SavePayrollLegalParametersCommand, PayrollLegalParameterDto>
{
    /// <inheritdoc/>
    public Task<PayrollLegalParameterDto> Handle(SavePayrollLegalParametersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollLegalParameterDto> HandleCoreAsync(SavePayrollLegalParametersCommand request, CancellationToken cancellationToken)
    {
        var topic = request.Topic.ToLowerInvariant();
        if (!PayrollLegalTopics.All.Contains(topic, StringComparer.Ordinal))
        {
            throw PayrollErrors.LegalTopicNotFound();
        }

        var year = request.Year;
        var tenantId = tenant.TenantId;
        var existing = (await parameters.ListAsync(p => p.Topic == topic && p.Year == year && p.TenantId != null && p.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var row = existing ?? new PayrollLegalParameter { Topic = topic, Year = year };
        row.Parameters = PayrollAnnualParameterJson.Write(request.Parameters.Value!);
        row.Source = request.Source.Value!.Trim();
        if (existing is null)
        {
            row.AssignTenant(tenantId);
            await parameters.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            parameters.Update(row);
        }

        return mapper.Map<PayrollLegalParameterDto>(row);
    }
}
