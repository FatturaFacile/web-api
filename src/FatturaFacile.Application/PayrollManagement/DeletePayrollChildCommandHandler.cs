// <copyright file="DeletePayrollChildCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="DeletePayrollChildCommand"/>.</summary>
/// <param name="children">The children.</param>
public sealed class DeletePayrollChildCommandHandler(IRepository<PayrollEmployeeChild> children) : IRequestHandler<DeletePayrollChildCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePayrollChildCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePayrollChildCommand request, CancellationToken cancellationToken)
    {
        var child = await children.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.ChildNotFound();
        children.Remove(child);
        return Unit.Value;
    }
}
