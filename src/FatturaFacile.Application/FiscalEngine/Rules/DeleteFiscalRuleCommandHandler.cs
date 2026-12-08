// <copyright file="DeleteFiscalRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalEngine;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// Removes a rule of the company (a logical delete).
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="writer">The write rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteFiscalRuleCommandHandler(IRepository<FiscalRule> rules, FiscalRuleWriter writer, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteFiscalRuleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteFiscalRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var rule = await writer.RequireOwnAsync(id, cancellationToken).ConfigureAwait(false);
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
