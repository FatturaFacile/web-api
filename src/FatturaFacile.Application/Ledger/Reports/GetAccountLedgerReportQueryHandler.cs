// <copyright file="GetAccountLedgerReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Handles <see cref="GetAccountLedgerReportQuery"/>.
/// </summary>
/// <param name="accounts">The account repository.</param>
/// <param name="service">The account ledger service.</param>
public sealed class GetAccountLedgerReportQueryHandler(IRepository<LedgerAccount> accounts, AccountLedgerReportService service)
    : IRequestHandler<GetAccountLedgerReportQuery, AccountLedgerReportDto>
{
    /// <inheritdoc/>
    public Task<AccountLedgerReportDto> Handle(GetAccountLedgerReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AccountLedgerReportDto> HandleCoreAsync(GetAccountLedgerReportQuery query, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(query.AccountId!.Value, cancellationToken).ConfigureAwait(false) ?? throw LedgerErrors.AccountMissing();
        var filter = ReportFilter.From(query.Ledger, query.CostCenterId, query.ProfitCenterId, query.ProjectId);
        return await service
            .BuildAsync(account, query.From!.Value, query.To!.Value, query.Page ?? 1, query.PerPage ?? GetAccountLedgerReportQuery.DefaultPerPage, filter, cancellationToken)
            .ConfigureAwait(false);
    }
}
