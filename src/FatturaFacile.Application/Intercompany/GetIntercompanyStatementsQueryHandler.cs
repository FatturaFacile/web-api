// <copyright file="GetIntercompanyStatementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyStatementsQuery"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="statements">The statements.</param>
public sealed class GetIntercompanyStatementsQueryHandler(
    IntercompanyRunAccess access,
    IntercompanyStatementsService statements)
    : IRequestHandler<GetIntercompanyStatementsQuery, IntercompanyStatementsDto>
{
    /// <inheritdoc />
    public Task<IntercompanyStatementsDto> Handle(GetIntercompanyStatementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyStatementsDto> HandleCoreAsync(GetIntercompanyStatementsQuery request, CancellationToken cancellationToken)
    {
        var (run, group) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        return await statements.BuildAsync(run, group, request.Standard, request.Statement, cancellationToken).ConfigureAwait(false);
    }
}
