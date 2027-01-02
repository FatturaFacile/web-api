// <copyright file="ListCrmMdfClaimsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="ListCrmMdfClaimsQuery"/>.</summary>
/// <param name="claims">The claims.</param>
/// <param name="funds">The funds.</param>
public sealed class ListCrmMdfClaimsQueryHandler(IRepository<CrmMdfClaim> claims, IRepository<CrmMdfFund> funds)
    : IRequestHandler<ListCrmMdfClaimsQuery, IReadOnlyList<CrmMdfClaimDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmMdfClaimDto>> Handle(ListCrmMdfClaimsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(CrmMdfClaim claim, ListCrmMdfClaimsQuery request) =>
        (request.FundId is null || claim.FundId == request.FundId)
        && (string.IsNullOrEmpty(request.Status) || string.Equals(claim.Status, request.Status, StringComparison.Ordinal));

    private async Task<IReadOnlyList<CrmMdfClaimDto>> HandleCoreAsync(ListCrmMdfClaimsQuery request, CancellationToken cancellationToken)
    {
        if (request.FundId is { } fundId && !await funds.AnyAsync(f => f.Id == fundId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(CrmMdfFund), fundId);
        }

        var rows = await claims.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var wanted = rows
            .Where(c => Matches(c, request))
            .OrderByDescending(c => c.CreatedAt)
            .ThenByDescending(c => c.Id)
            .Select(CrmMdfClaimDto.From);
        return [.. wanted];
    }
}
