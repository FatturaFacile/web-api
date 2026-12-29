// <copyright file="CreateChildcareGroupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="CreateChildcareGroupCommand"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="groups">The groups.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateChildcareGroupCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareGroup> groups,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateChildcareGroupCommand, ChildcareGroupDto>
{
    /// <inheritdoc/>
    public Task<ChildcareGroupDto> Handle(CreateChildcareGroupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareGroupDto> HandleCoreAsync(CreateChildcareGroupCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var group = new ChildcareGroup { Name = request.Name!.Trim(), Capacity = request.Capacity ?? 0 };
        await groups.AddAsync(group, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ChildcareGroupDto>(group);
    }
}
