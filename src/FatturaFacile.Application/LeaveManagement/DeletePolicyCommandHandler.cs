// <copyright file="DeletePolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="DeletePolicyCommand"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePolicyCommandHandler(IRepository<LmEntitlementPolicy> policies, LmActors actors, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePolicyCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePolicyCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var policy = await policies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LmErrors.PolicyNotFound();
        policies.Remove(policy);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
