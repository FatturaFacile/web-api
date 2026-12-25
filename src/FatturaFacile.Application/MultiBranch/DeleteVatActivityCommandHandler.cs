// <copyright file="DeleteVatActivityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="DeleteVatActivityCommand"/>.</summary>
/// <param name="activities">The activities.</param>
/// <param name="branches">The branches.</param>
/// <param name="vatEntries">The VAT register entries.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteVatActivityCommandHandler(
    IRepository<SeparateVatActivityArt36> activities,
    IRepository<Branch> branches,
    IRepository<ItalianVatRegisterEntry> vatEntries,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteVatActivityCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteVatActivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteVatActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = await activities.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MultiBranchErrors.ActivityNotFound();
        var id = activity.Id;
        if (await branches.AnyAsync(b => b.SeparateVatActivityArt36Id == id, cancellationToken).ConfigureAwait(false)
            || await vatEntries.AnyAsync(e => e.SeparateVatActivityArt36Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw MultiBranchErrors.ActivityInUse();
        }

        activities.Remove(activity);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
