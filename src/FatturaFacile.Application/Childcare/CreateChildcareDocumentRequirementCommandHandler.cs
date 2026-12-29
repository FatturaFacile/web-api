// <copyright file="CreateChildcareDocumentRequirementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="CreateChildcareDocumentRequirementCommand"/>.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="requirements">The forms.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateChildcareDocumentRequirementCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareDocumentRequirement> requirements,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateChildcareDocumentRequirementCommand, ChildcareDocumentRequirementDto>
{
    /// <inheritdoc/>
    public Task<ChildcareDocumentRequirementDto> Handle(CreateChildcareDocumentRequirementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareDocumentRequirementDto> HandleCoreAsync(CreateChildcareDocumentRequirementCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var requirement = new ChildcareDocumentRequirement
        {
            Name = request.Name!.Trim(),
            RequiresSignature = request.RequiresSignature ?? false,
            IsMandatory = request.IsMandatory ?? true,
        };
        await requirements.AddAsync(requirement, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ChildcareDocumentRequirementDto>(requirement);
    }
}
