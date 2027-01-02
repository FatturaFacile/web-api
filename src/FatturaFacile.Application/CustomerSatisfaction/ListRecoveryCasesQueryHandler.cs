// <copyright file="ListRecoveryCasesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Lists the recovery cases.
/// </summary>
/// <param name="cases">The cases.</param>
/// <param name="executor">The query executor.</param>
/// <param name="views">The views.</param>
public sealed class ListRecoveryCasesQueryHandler(IRepository<DetractorRecoveryCase> cases, IQueryExecutor executor, SurveyAnswerViews views)
    : IRequestHandler<ListRecoveryCasesQuery, GridPagedResult<RecoveryCaseDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<RecoveryCaseDto>> Handle(ListRecoveryCasesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<RecoveryCaseDto>> HandleCoreAsync(ListRecoveryCasesQuery request, CancellationToken cancellationToken)
    {
        var query = cases.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(c => c.Status == request.Status);
        }

        if (request.OpenOnly)
        {
            query = query.Where(c => c.Status != RecoveryWorkflow.Resolved && c.Status != RecoveryWorkflow.Closed);
        }

        if (!string.IsNullOrEmpty(request.Priority))
        {
            query = query.Where(c => c.Priority == request.Priority);
        }

        if (request.CustomerId is { } customer)
        {
            query = query.Where(c => c.CustomerId == customer);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderBy(c => c.SlaDueAt).ThenBy(c => c.Id).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        var items = await views.CasesAsync(rows, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<RecoveryCaseDto>(items, total, request.Page, request.PerPage);
    }
}
