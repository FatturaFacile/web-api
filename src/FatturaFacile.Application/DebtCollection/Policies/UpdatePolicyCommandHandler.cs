// <copyright file="UpdatePolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Handles <see cref="UpdatePolicyCommand"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="writer">The policy writer.</param>
/// <param name="reader">The policy reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdatePolicyCommandHandler(IRepository<DunningPolicy> policies, PolicyWriter writer, PolicyReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePolicyCommand, PolicyDto>
{
    /// <inheritdoc/>
    public Task<PolicyDto> Handle(UpdatePolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PolicyDto> HandleCoreAsync(UpdatePolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await policies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DebtCollectionErrors.PolicyNotFound();
        await writer.SaveAsync(policy, isNew: false, request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.FindAsync(policy.Id, cancellationToken).ConfigureAwait(false))!;
    }
}
