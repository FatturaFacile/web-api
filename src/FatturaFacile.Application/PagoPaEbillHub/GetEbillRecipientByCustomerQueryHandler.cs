// <copyright file="GetEbillRecipientByCustomerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Handles <see cref="GetEbillRecipientByCustomerQuery"/>.</summary>
/// <param name="contacts">The customers.</param>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetEbillRecipientByCustomerQueryHandler(
    IRepository<Contact> contacts,
    IRepository<EbillRecipientSubscription> subscriptions,
    IMapper mapper)
    : IRequestHandler<GetEbillRecipientByCustomerQuery, EbillSubscriptionDto>
{
    /// <inheritdoc/>
    public Task<EbillSubscriptionDto> Handle(GetEbillRecipientByCustomerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillSubscriptionDto> HandleCoreAsync(GetEbillRecipientByCustomerQuery request, CancellationToken cancellationToken)
    {
        var customer = await contacts.GetByIdAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);
        if (customer is not { IsDeleted: false })
        {
            throw HubErrors.CustomerNotFound();
        }

        var customerId = customer.Id;
        var rows = await subscriptions.ListAsync(s => s.CustomerId == customerId, cancellationToken).ConfigureAwait(false);
        var latest = rows.OrderByDescending(s => s.LastVerifiedAt ?? s.CreatedAt).ThenBy(s => s.Id).FirstOrDefault() ?? throw HubErrors.SubscriptionNotFound();
        return mapper.Map<EbillSubscriptionDto>(latest);
    }
}
