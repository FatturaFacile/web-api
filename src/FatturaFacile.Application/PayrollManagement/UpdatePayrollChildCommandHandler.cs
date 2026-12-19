// <copyright file="UpdatePayrollChildCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="UpdatePayrollChildCommand"/>.</summary>
/// <param name="children">The children.</param>
/// <param name="writer">The child writer.</param>
public sealed class UpdatePayrollChildCommandHandler(IRepository<PayrollEmployeeChild> children, PayrollEmployeeChildWriter writer) : IRequestHandler<UpdatePayrollChildCommand, PayrollEmployeeChildDto>
{
    /// <inheritdoc/>
    public Task<PayrollEmployeeChildDto> Handle(UpdatePayrollChildCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollEmployeeChildDto> HandleCoreAsync(UpdatePayrollChildCommand request, CancellationToken cancellationToken)
    {
        var child = await children.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.ChildNotFound();
        return await writer.SaveAsync(child, request, cancellationToken).ConfigureAwait(false);
    }
}
