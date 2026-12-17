// <copyright file="GetAccountingSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Accounting;

/// <summary>Reads the accounts of the manufacturing postings.</summary>
/// <param name="accounts">The accounts.</param>
public sealed class GetAccountingSettingsQueryHandler(ManufacturingAccounts accounts)
    : IRequestHandler<GetAccountingSettingsQuery, AccountingSettingsDto>
{
    /// <inheritdoc/>
    public Task<AccountingSettingsDto> Handle(GetAccountingSettingsQuery request, CancellationToken cancellationToken) =>
        accounts.ReadAsync(cancellationToken);
}
