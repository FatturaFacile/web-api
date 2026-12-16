// <copyright file="SaveAccountMappingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.AccountMappings;

/// <summary>Handles <see cref="SaveAccountMappingsCommand"/> (Laravel "AccountMappingService::save").</summary>
/// <param name="mappings">The account mappings.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="reader">The mapping reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveAccountMappingsCommandHandler(
    IRepository<FxAccountMapping> mappings,
    IRepository<LedgerAccount> accounts,
    AccountMappingReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveAccountMappingsCommand, IReadOnlyList<AccountMappingDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AccountMappingDto>> Handle(SaveAccountMappingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AccountMappingDto>> HandleCoreAsync(SaveAccountMappingsCommand request, CancellationToken cancellationToken)
    {
        var existing = new List<FxAccountMapping>(await mappings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false));
        foreach (var input in request.Mappings.Value!)
        {
            var role = input.Role.Value!;
            var accountId = input.AccountId.Value!.Value;
            if (!await accounts.AnyAsync(a => a.Id == accountId, cancellationToken).ConfigureAwait(false))
            {
                throw FxHedgingErrors.AccountNotFound(role);
            }

            var row = existing.Find(m => string.Equals(m.Role, role, StringComparison.Ordinal));
            if (row is null)
            {
                row = new FxAccountMapping { Role = role, AccountId = accountId };
                await mappings.AddAsync(row, cancellationToken).ConfigureAwait(false);
                existing.Add(row);
            }
            else
            {
                row.AccountId = accountId;
                mappings.Update(row);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.OverviewAsync(cancellationToken).ConfigureAwait(false);
    }
}
