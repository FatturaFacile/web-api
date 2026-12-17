// <copyright file="ListDocumentDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Handles <see cref="ListDocumentDeliveriesQuery"/>.</summary>
/// <param name="deliveries">The deliveries dependency.</param>
/// <param name="access">The access dependency.</param>
/// <param name="recorder">The recorder dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
public sealed class ListDocumentDeliveriesQueryHandler(IRepository<DocumentDelivery> deliveries, DossierAccess access, DossierRecorder recorder, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<ListDocumentDeliveriesQuery, IReadOnlyList<DocumentDeliveryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DocumentDeliveryDto>> Handle(ListDocumentDeliveriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<DocumentDeliveryDto>> HandleCoreAsync(ListDocumentDeliveriesQuery request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = employee.Id;
        var found = await deliveries.ListAsync(x => x.EmployeeId == id, cancellationToken).ConfigureAwait(false);
        await recorder.ReadAsync(id.ToString("D"), "documents_listed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(x => x.PublishedAt).Select(mapper.Map<DocumentDeliveryDto>)];
    }
}
