// <copyright file="FailOaiWebhookEventCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="FailOaiWebhookEventCommand"/>. The stored message holds no internal detail.</summary>
/// <param name="events">The callbacks.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class FailOaiWebhookEventCommandHandler(IRepository<OaiWebhookEvent> events, IUnitOfWork unitOfWork)
    : IRequestHandler<FailOaiWebhookEventCommand, bool>
{
    /// <summary>The stored error of a callback that could not be applied.</summary>
    public const string Message = "The callback could not be applied.";

    /// <inheritdoc/>
    public Task<bool> Handle(FailOaiWebhookEventCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        if (await events.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { IsDeleted: false } row)
        {
            return false;
        }

        row.Status = OaiWebhookStatuses.Failed;
        row.Attempts++;
        row.ErrorMessage = Message;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
