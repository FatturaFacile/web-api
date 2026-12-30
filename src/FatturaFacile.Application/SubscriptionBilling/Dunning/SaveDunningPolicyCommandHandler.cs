// <copyright file="SaveDunningPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Dunning;

/// <summary>
/// Handles <see cref="SaveDunningPolicyCommand"/> (Laravel "DunningController::update"): changes the default policy of the company, or
/// creates it.
/// </summary>
/// <param name="policies">The dunning policies.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveDunningPolicyCommandHandler(IRepository<DunningPolicy> policies, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveDunningPolicyCommand, DunningPolicyDto>
{
    /// <inheritdoc/>
    public Task<DunningPolicyDto> Handle(SaveDunningPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DunningPolicyDto> HandleCoreAsync(SaveDunningPolicyCommand command, CancellationToken cancellationToken)
    {
        var stored = (await policies.ListAsync(p => p.IsDefault, cancellationToken).ConfigureAwait(false)).OrderBy(p => p.CreatedAt).FirstOrDefault();
        var existing = stored is null ? null : await policies.GetByIdAsync(stored.Id, cancellationToken).ConfigureAwait(false);
        var policy = existing ?? new DunningPolicy();
        policy.Save(
            command.PolicyName.Value!,
            command.SoftReminderDays.Value!.Value,
            command.FormalNoticeDays.Value!.Value,
            command.SuspensionDays.Value!.Value,
            command.TerminationDays.Value!.Value,
            command.MaxCollectionRetries.Value,
            command.RetryIntervalDays.Value);
        if (existing is null)
        {
            policy.AssignTenant(tenants.TenantId);
            await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DunningPolicyPresenter.Present(policy);
    }
}
