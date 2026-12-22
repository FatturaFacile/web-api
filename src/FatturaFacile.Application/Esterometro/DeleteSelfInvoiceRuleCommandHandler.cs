// <copyright file="DeleteSelfInvoiceRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="DeleteSelfInvoiceRuleCommand"/>; a global rule cannot be deleted.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSelfInvoiceRuleCommandHandler(IRepository<SelfInvoiceClassificationRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSelfInvoiceRuleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteSelfInvoiceRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteSelfInvoiceRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) is { TenantId: not null } found
            ? found
            : throw EsterometroErrors.RuleNotFound();
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
