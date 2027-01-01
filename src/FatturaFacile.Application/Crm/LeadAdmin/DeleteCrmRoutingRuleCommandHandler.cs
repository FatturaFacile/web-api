// <copyright file="DeleteCrmRoutingRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="DeleteCrmRoutingRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmRoutingRuleCommandHandler(IRepository<CrmLeadRoutingRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmRoutingRuleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmRoutingRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmRoutingRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLeadRoutingRule), request.Id);
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
