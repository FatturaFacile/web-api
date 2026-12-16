// <copyright file="DeletePolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Handles <see cref="DeletePolicyCommand"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="levels">The levels.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePolicyCommandHandler(IRepository<DunningPolicy> policies, IRepository<DunningPolicyLevel> levels, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePolicyCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeletePolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeletePolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await policies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DebtCollectionErrors.PolicyNotFound();
        foreach (var level in await levels.ListAsync(l => l.PolicyId == policy.Id, cancellationToken).ConfigureAwait(false))
        {
            levels.Remove(level);
        }

        policies.Remove(policy);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
