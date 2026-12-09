// <copyright file="GetChartOfAccountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DTOs;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Features.Accounting.Queries;

/// <summary>
/// Handler for <see cref="GetChartOfAccountsQuery"/>: lists the active accounts of the module chart.
/// </summary>
/// <param name="repository">The ledger account repository.</param>
public sealed class GetChartOfAccountsQueryHandler(IRepository<LedgerAccount> repository) : IRequestHandler<GetChartOfAccountsQuery, IReadOnlyList<ChartOfAccountDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChartOfAccountDto>> Handle(GetChartOfAccountsQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<ChartOfAccountDto> result =
        [
            .. repository.Query()
                .Where(a => a.IsActive && a.DeletedAt == null)
                .OrderBy(a => a.AccountCode)
                .ToList()
                .Select(static a => new ChartOfAccountDto
                {
                    Id = a.Id,
                    TenantId = a.TenantId,
                    Code = a.AccountCode,
                    Name = a.Name,
                    Type = a.AccountType,
                    Standard = a.Standard,
                    NormalBalance = a.NormalBalance,
                    Currency = a.Currency,
                    AllowsManualPosting = a.AllowsManualPosting,
                    IsActive = a.IsActive,
                }),
        ];

        return Task.FromResult(result);
    }
}
