// <copyright file="CreateShiftExceptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="CreateShiftExceptionCommand"/>: the exception is applied at the next generation.</summary>
/// <param name="exceptions">The exceptions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateShiftExceptionCommandHandler(IRepository<ShiftException> exceptions, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateShiftExceptionCommand, ShiftExceptionDto>
{
    /// <inheritdoc/>
    public Task<ShiftExceptionDto> Handle(CreateShiftExceptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShiftExceptionDto> HandleCoreAsync(CreateShiftExceptionCommand request, CancellationToken cancellationToken)
    {
        var exception = new ShiftException
        {
            ExceptionDate = request.ExceptionDate.Value!.Value,
            EmployeeId = request.EmployeeId.Or(fallback: null),
            DepartmentId = request.DepartmentId.Or(fallback: null),
            ShiftTypeId = request.ShiftTypeId.Or(fallback: null),
            Reason = request.Reason.Or(fallback: null),
        };
        await exceptions.AddAsync(exception, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ShiftViews.ExceptionOf(exception);
    }
}
