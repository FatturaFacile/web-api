// <copyright file="UpdateLeaveTypeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="UpdateLeaveTypeCommand"/>.</summary>
/// <param name="types">The leave types.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateLeaveTypeCommandHandler(IRepository<LeaveType> types, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<UpdateLeaveTypeCommand, LeaveTypeDto>
{
    /// <inheritdoc/>
    public Task<LeaveTypeDto> Handle(UpdateLeaveTypeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaveTypeDto> HandleCoreAsync(UpdateLeaveTypeCommand request, CancellationToken cancellationToken)
    {
        var type = await types.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.LeaveTypeNotFound();
        LeaveChanges.Apply(type, request);
        var code = type.Code;
        if (await types.AnyAsync(x => x.Code == code && x.Id != request.Id, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.LeaveTypeCodeExists();
        }

        types.Update(type);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LeaveTypeDto>(type);
    }
}
