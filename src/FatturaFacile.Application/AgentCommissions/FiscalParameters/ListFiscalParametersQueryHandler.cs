// <copyright file="ListFiscalParametersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.FiscalParameters;

/// <summary>
/// Handles <see cref="ListFiscalParametersQuery"/>: by code, mandate and year, the rows without mandate or year after the others
/// (the PostgreSQL order of the PHP query).
/// </summary>
/// <param name="parameters">The fiscal parameters.</param>
public sealed class ListFiscalParametersQueryHandler(IRepository<FiscalParameter> parameters)
    : IRequestHandler<ListFiscalParametersQuery, IReadOnlyList<FiscalParameterDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<FiscalParameterDto>> Handle(ListFiscalParametersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<FiscalParameterDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await parameters.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .OrderBy(p => p.Code, StringComparer.Ordinal)
                .ThenBy(p => p.MandateType is null ? 1 : 0)
                .ThenBy(p => p.MandateType, StringComparer.Ordinal)
                .ThenBy(p => p.Year is null ? 1 : 0)
                .ThenBy(p => p.Year)
                .ThenBy(p => p.Id.ToString(), StringComparer.Ordinal)
                .Select(FiscalParameterDto.From),
        ];
    }
}
