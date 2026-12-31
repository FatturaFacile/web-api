// <copyright file="GetPaymentLinkQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Handles <see cref="GetPaymentLinkQuery"/>.</summary>
/// <param name="links">The links.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPaymentLinkQueryHandler(IRepository<PortalPaymentLink> links, IMapper mapper)
    : IRequestHandler<GetPaymentLinkQuery, PaymentLinkDto>
{
    /// <inheritdoc/>
    public Task<PaymentLinkDto> Handle(GetPaymentLinkQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentLinkDto> HandleCoreAsync(GetPaymentLinkQuery request, CancellationToken cancellationToken)
    {
        var link = await links.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PaymentErrors.LinkNotFound();
        return mapper.Map<PaymentLinkDto>(link);
    }
}
