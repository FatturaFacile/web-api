// <copyright file="DeleteCrmLeadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="DeleteCrmLeadCommand"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmLeadCommandHandler(
    IRepository<CrmLead> leads,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmLeadCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmLeadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmLeadCommand request, CancellationToken cancellationToken)
    {
        var lead = await leads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLead), request.Id);
        leads.Remove(lead);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
