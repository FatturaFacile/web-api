// <copyright file="GetSequenceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="GetSequenceQuery"/>.</summary>
/// <param name="records">The sequences the user may work on.</param>
/// <param name="views">The sequence views.</param>
public sealed class GetSequenceQueryHandler(SequenceRecords records, SequenceViews views) : IRequestHandler<GetSequenceQuery, SectionalSequenceDto>
{
    /// <inheritdoc/>
    public Task<SectionalSequenceDto> Handle(GetSequenceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SectionalSequenceDto> HandleCoreAsync(GetSequenceQuery request, CancellationToken cancellationToken)
    {
        var sequence = await records.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(sequence, cancellationToken).ConfigureAwait(false);
    }
}
