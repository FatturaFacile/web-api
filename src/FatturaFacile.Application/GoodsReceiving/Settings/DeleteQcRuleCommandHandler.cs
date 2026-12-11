// <copyright file="DeleteQcRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Handles <see cref="DeleteQcRuleCommand"/> (Laravel "GoodsReceivingSettingsService::deleteQcRule"): the rule is soft-deleted by
/// a buyer.
/// </summary>
/// <param name="rules">The quality-control protocols.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteQcRuleCommandHandler(
    IRepository<GoodsReceivingQcRule> rules,
    GoodsReceivingAccess access,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteQcRuleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteQcRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteQcRuleCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureBuyerAsync(cancellationToken).ConfigureAwait(false);
        var rule = await rules.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw GoodsReceivingErrors.QcRule();
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
