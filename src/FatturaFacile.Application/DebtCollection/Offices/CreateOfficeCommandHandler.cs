// <copyright file="CreateOfficeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>Handles <see cref="CreateOfficeCommand"/>.</summary>
/// <param name="offices">The offices.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateOfficeCommandHandler(IRepository<EnforcementOffice> offices, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateOfficeCommand, EnforcementOfficeDto>
{
    /// <inheritdoc/>
    public Task<EnforcementOfficeDto> Handle(CreateOfficeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EnforcementOfficeDto> HandleCoreAsync(CreateOfficeCommand request, CancellationToken cancellationToken)
    {
        var office = new EnforcementOffice();
        OfficeRules.Apply(office, request);
        await offices.AddAsync(office, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<EnforcementOfficeDto>(office);
    }
}
