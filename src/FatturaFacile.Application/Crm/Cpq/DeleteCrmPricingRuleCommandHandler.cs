// <copyright file="DeleteCrmPricingRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Handles <see cref="DeleteCrmPricingRuleCommand"/>.</summary>
/// <param name="rules">The records.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmPricingRuleCommandHandler(
    IRepository<CrmPricingRule> rules,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmPricingRuleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmPricingRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmPricingRuleCommand request, CancellationToken cancellationToken)
    {
        var record = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmPricingRule), request.Id);
        rules.Remove(record);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
