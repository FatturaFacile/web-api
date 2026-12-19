// <copyright file="DeletePayrollAgreementLevelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="DeletePayrollAgreementLevelCommand"/>.</summary>
/// <param name="levels">The levels.</param>
/// <param name="finder">The agreement finder.</param>
public sealed class DeletePayrollAgreementLevelCommandHandler(IRepository<PayrollCollectiveAgreementLevel> levels, PayrollAgreements finder)
    : IRequestHandler<DeletePayrollAgreementLevelCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePayrollAgreementLevelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePayrollAgreementLevelCommand request, CancellationToken cancellationToken)
    {
        var agreement = await finder.RequireOwnedAsync(request.AgreementId, cancellationToken).ConfigureAwait(false);
        var level = (await levels.ListAsync(l => l.Id == request.LevelId && l.AgreementId == agreement.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw PayrollErrors.AgreementLevelNotFound();
        levels.Remove(level);
        return Unit.Value;
    }
}
