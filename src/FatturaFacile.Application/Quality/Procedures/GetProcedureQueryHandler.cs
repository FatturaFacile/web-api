// <copyright file="GetProcedureQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Handles <see cref="GetProcedureQuery"/>.</summary>
/// <param name="book">The procedure book.</param>
public sealed class GetProcedureQueryHandler(ProcedureBook book) : IRequestHandler<GetProcedureQuery, ProcedureDto>
{
    /// <inheritdoc/>
    public Task<ProcedureDto> Handle(GetProcedureQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcedureDto> HandleCoreAsync(GetProcedureQuery request, CancellationToken cancellationToken) =>
        book.Describe(await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
