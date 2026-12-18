// <copyright file="CreateLeaveTypeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="CreateLeaveTypeCommand"/>.</summary>
/// <param name="types">The leave types.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateLeaveTypeCommandHandler(IRepository<LeaveType> types, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<CreateLeaveTypeCommand, LeaveTypeDto>
{
    /// <inheritdoc/>
    public Task<LeaveTypeDto> Handle(CreateLeaveTypeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaveTypeDto> HandleCoreAsync(CreateLeaveTypeCommand request, CancellationToken cancellationToken)
    {
        var type = new LeaveType();
        LeaveChanges.Apply(type, request);
        var code = type.Code;
        if (await types.AnyAsync(x => x.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.LeaveTypeCodeExists();
        }

        await types.AddAsync(type, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LeaveTypeDto>(type);
    }
}
