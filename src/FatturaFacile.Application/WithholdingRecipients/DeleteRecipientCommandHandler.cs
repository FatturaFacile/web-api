// <copyright file="DeleteRecipientCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="DeleteRecipientCommand"/>.</summary>
/// <param name="records">The recipients.</param>
/// <param name="profiles">The recipients, to remove one.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRecipientCommandHandler(RecipientRecords records, IRepository<RecipientProfile> profiles, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRecipientCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRecipientCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteRecipientCommand request, CancellationToken cancellationToken)
    {
        var profile = await records.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (await records.HasSettlementsAsync(profile.Id, cancellationToken).ConfigureAwait(false))
        {
            throw WithholdingRecipientErrors.RecipientHasSettlements();
        }

        profiles.Remove(profile);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
