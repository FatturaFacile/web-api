// <copyright file="SaveAccountDefaultCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.AccountDefaults;

/// <summary>Handles <see cref="SaveAccountDefaultCommand"/> (Laravel "AccountDefaultService::save").</summary>
/// <param name="defaults">The stored rows.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveAccountDefaultCommandHandler(IRepository<PortfolioAccountDefault> defaults, ITenantProvider tenantProvider, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveAccountDefaultCommand, AccountDefaultDto>
{
    /// <inheritdoc/>
    public Task<AccountDefaultDto> Handle(SaveAccountDefaultCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AccountDefaultDto> HandleCoreAsync(SaveAccountDefaultCommand request, CancellationToken cancellationToken)
    {
        var role = PortfolioAccountRoles.Find(request.Role)?.Role ?? throw BillsPortfolioErrors.UnknownRole();
        var tenant = tenantProvider.TenantId;
        var row = (await defaults.ListAsync(d => d.TenantId == tenant && d.Role == role, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var isNew = row is null;
        row ??= new PortfolioAccountDefault(role);
        row.Point(request.AccountCode.Value!, request.AccountName.Value!, request.AccountType.Value!, request.NormalBalance.Value!, request.IsActive.Value ?? true);
        if (isNew)
        {
            await defaults.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            defaults.Update(row);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new AccountDefaultDto(role, row.AccountCode, row.AccountName, row.AccountType, row.NormalBalance, row.IsActive, IsCustom: true);
    }
}
