// <copyright file="SaveCustomsServiceDiscountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Handles <see cref="SaveCustomsServiceDiscountCommand"/>.</summary>
/// <param name="discounts">The discounts.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveCustomsServiceDiscountCommandHandler(IRepository<CustomsServiceDiscount> discounts, IRepository<Contact> contacts, IMapper mapper)
    : IRequestHandler<SaveCustomsServiceDiscountCommand, CustomsServiceDiscountDto>
{
    /// <inheritdoc/>
    public Task<CustomsServiceDiscountDto> Handle(SaveCustomsServiceDiscountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsServiceDiscountDto> HandleCoreAsync(SaveCustomsServiceDiscountCommand request, CancellationToken cancellationToken)
    {
        var contactId = request.ContactId.Value.GetValueOrDefault();
        var serviceType = request.ServiceType.Value!;
        if (!await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.InvalidReference("contact_id");
        }

        var found = await discounts.ListAsync(d => d.ContactId == contactId && d.ServiceType == serviceType, cancellationToken).ConfigureAwait(false);
        CustomsServiceDiscount discount;
        if (found.Count == 0)
        {
            discount = new CustomsServiceDiscount { ContactId = contactId, ServiceType = serviceType };
            await discounts.AddAsync(discount, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            discount = await discounts.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) ?? found[0];
        }

        discount.DiscountPercent = request.DiscountPercent.Value.GetValueOrDefault();
        return mapper.Map<CustomsServiceDiscountDto>(discount);
    }
}
