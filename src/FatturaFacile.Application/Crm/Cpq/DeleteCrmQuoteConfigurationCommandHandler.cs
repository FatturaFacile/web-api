// <copyright file="DeleteCrmQuoteConfigurationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Handles <see cref="DeleteCrmQuoteConfigurationCommand"/>.</summary>
/// <param name="quotes">The records.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmQuoteConfigurationCommandHandler(
    IRepository<CrmQuoteConfiguration> quotes,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmQuoteConfigurationCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmQuoteConfigurationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmQuoteConfigurationCommand request, CancellationToken cancellationToken)
    {
        var record = await quotes.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmQuoteConfiguration), request.Id);
        CrmQuoteRules.EnsureEditable(record);
        quotes.Remove(record);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
