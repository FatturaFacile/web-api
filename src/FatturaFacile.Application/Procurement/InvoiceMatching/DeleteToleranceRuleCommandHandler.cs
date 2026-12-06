// <copyright file="DeleteToleranceRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Handles <see cref="DeleteToleranceRuleCommand"/>.
/// </summary>
/// <param name="rules">The tolerance rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteToleranceRuleCommandHandler(IRepository<InvoiceMatchToleranceRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteToleranceRuleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteToleranceRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteToleranceRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(InvoiceMatchToleranceRule), request.Id);
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
