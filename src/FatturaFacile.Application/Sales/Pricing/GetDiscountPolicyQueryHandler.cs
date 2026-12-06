// <copyright file="GetDiscountPolicyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Handles <see cref="GetDiscountPolicyQuery"/>.
/// </summary>
/// <param name="policies">The discount policy repository.</param>
/// <param name="rules">The rule repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetDiscountPolicyQueryHandler(IRepository<DiscountPolicy> policies, IRepository<DiscountPolicyRule> rules, IMapper mapper)
    : IRequestHandler<GetDiscountPolicyQuery, DiscountPolicyDto>
{
    /// <inheritdoc/>
    public Task<DiscountPolicyDto> Handle(GetDiscountPolicyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<DiscountPolicyDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var policy = await policies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DiscountPolicy), id);
        var children = await rules.ListAsync(r => r.DiscountPolicyId == id, cancellationToken).ConfigureAwait(false);
        return DiscountPolicyProjection.Assemble(mapper, policy, children);
    }
}
