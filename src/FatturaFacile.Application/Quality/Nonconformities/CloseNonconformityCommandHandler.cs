// <copyright file="CloseNonconformityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Closes a non-conformity: every action verified or cancelled; a major or critical one also needs a root cause and a verified corrective action.</summary>
/// <param name="book">The non-conformities.</param>
/// <param name="closer">The closing rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseNonconformityCommandHandler(NonconformityBook book, NonconformityCloser closer, IUnitOfWork unitOfWork) : IRequestHandler<CloseNonconformityCommand, NonconformityDto>
{
    /// <inheritdoc/>
    public Task<NonconformityDto> Handle(CloseNonconformityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NonconformityDto> HandleCoreAsync(CloseNonconformityCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await closer.CloseAsync(record, request.ClosureNotes.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(record, cancellationToken).ConfigureAwait(false);
    }
}
