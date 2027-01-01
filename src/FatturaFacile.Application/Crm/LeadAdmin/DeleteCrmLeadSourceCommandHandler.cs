// <copyright file="DeleteCrmLeadSourceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="DeleteCrmLeadSourceCommand"/>.</summary>
/// <param name="sources">The sources.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmLeadSourceCommandHandler(IRepository<CrmLeadSource> sources, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmLeadSourceCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmLeadSourceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmLeadSourceCommand request, CancellationToken cancellationToken)
    {
        var source = await sources.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLeadSource), request.Id);
        sources.Remove(source);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
