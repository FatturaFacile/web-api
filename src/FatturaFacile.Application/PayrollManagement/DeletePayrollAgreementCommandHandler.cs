// <copyright file="DeletePayrollAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="DeletePayrollAgreementCommand"/>.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="levels">The levels.</param>
/// <param name="finder">The agreement finder.</param>
public sealed class DeletePayrollAgreementCommandHandler(IRepository<PayrollCollectiveAgreement> agreements, IRepository<PayrollCollectiveAgreementLevel> levels, PayrollAgreements finder)
    : IRequestHandler<DeletePayrollAgreementCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePayrollAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePayrollAgreementCommand request, CancellationToken cancellationToken)
    {
        var agreement = await finder.RequireOwnedAsync(request.Id, cancellationToken).ConfigureAwait(false);
        foreach (var level in await levels.ListAsync(l => l.AgreementId == agreement.Id, cancellationToken).ConfigureAwait(false))
        {
            levels.Remove(level);
        }

        agreements.Remove(agreement);
        return Unit.Value;
    }
}
