// <copyright file="CreatePolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Handles <see cref="CreatePolicyCommand"/>.</summary>
/// <param name="writer">The policy writer.</param>
/// <param name="reader">The policy reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePolicyCommandHandler(PolicyWriter writer, PolicyReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePolicyCommand, PolicyDto>
{
    /// <inheritdoc/>
    public Task<PolicyDto> Handle(CreatePolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PolicyDto> HandleCoreAsync(CreatePolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = new DunningPolicy();
        await writer.SaveAsync(policy, isNew: true, request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.FindAsync(policy.Id, cancellationToken).ConfigureAwait(false))!;
    }
}
