// <copyright file="DeletePrivacyRetentionPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Handles <see cref="DeletePrivacyRetentionPolicyCommand"/>.
/// </summary>
/// <param name="policies">The policy repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePrivacyRetentionPolicyCommandHandler(IRepository<PrivacyRetentionPolicy> policies, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePrivacyRetentionPolicyCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePrivacyRetentionPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.EntryKey, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(string entryKey, CancellationToken cancellationToken)
    {
        var policy = (await policies.ListAsync(p => p.EntryKey == entryKey, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw EntityNotFoundException.For(nameof(PrivacyRetentionPolicy), entryKey);
        policies.Remove(policy);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
