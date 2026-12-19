// <copyright file="DeleteRetentionPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="DeleteRetentionPolicyCommand"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="documents">The documents.</param>
/// <param name="access">Who may do what.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRetentionPolicyCommandHandler(IRepository<DmsRetentionPolicy> policies, IRepository<DmsDocument> documents, DmsAccess access, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRetentionPolicyCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRetentionPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteRetentionPolicyCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var policy = await policies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DmsRetentionErrors.NotFound();
        foreach (var document in await documents.ListAsync(d => d.RetentionPolicyId == policy.Id, cancellationToken).ConfigureAwait(false))
        {
            document.RetentionPolicyId = null;
            documents.Update(document);
        }

        policies.Remove(policy);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
