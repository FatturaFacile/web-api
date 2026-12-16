// <copyright file="UpdateOfficeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>Handles <see cref="UpdateOfficeCommand"/>.</summary>
/// <param name="offices">The offices.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateOfficeCommandHandler(IRepository<EnforcementOffice> offices, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateOfficeCommand, EnforcementOfficeDto>
{
    /// <inheritdoc/>
    public Task<EnforcementOfficeDto> Handle(UpdateOfficeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EnforcementOfficeDto> HandleCoreAsync(UpdateOfficeCommand request, CancellationToken cancellationToken)
    {
        var office = await offices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DebtCollectionErrors.OfficeNotFound();
        OfficeRules.Apply(office, request);
        offices.Update(office);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<EnforcementOfficeDto>(office);
    }
}
