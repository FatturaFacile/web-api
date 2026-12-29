// <copyright file="ListChildcareFeePlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ListChildcareFeePlansQuery"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="feePlans">The fee plans.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListChildcareFeePlansQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareFeePlan> feePlans,
    IMapper mapper)
    : IRequestHandler<ListChildcareFeePlansQuery, IReadOnlyList<ChildcareFeePlanDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareFeePlanDto>> Handle(ListChildcareFeePlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareFeePlanDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await gate.RequireBillingAsync(cancellationToken).ConfigureAwait(false);
        var all = await feePlans.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. all.OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase).Select(mapper.Map<ChildcareFeePlanDto>)];
    }
}
