// <copyright file="GetComplaintQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Handles <see cref="GetComplaintQuery"/>.</summary>
/// <param name="book">The complaint book.</param>
public sealed class GetComplaintQueryHandler(ComplaintBook book) : IRequestHandler<GetComplaintQuery, ComplaintDto>
{
    /// <inheritdoc/>
    public Task<ComplaintDto> Handle(GetComplaintQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComplaintDto> HandleCoreAsync(GetComplaintQuery request, CancellationToken cancellationToken) =>
        book.Describe(await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
