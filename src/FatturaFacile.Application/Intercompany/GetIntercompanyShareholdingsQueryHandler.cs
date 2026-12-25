// <copyright file="GetIntercompanyShareholdingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyShareholdingsQuery"/>.
/// </summary>
/// <param name="access">The run access.</param>
public sealed class GetIntercompanyShareholdingsQueryHandler(
    IntercompanyRunAccess access)
    : IRequestHandler<GetIntercompanyShareholdingsQuery, IntercompanyShareholdingsDto>
{
    /// <inheritdoc />
    public Task<IntercompanyShareholdingsDto> Handle(GetIntercompanyShareholdingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyShareholdingsDto> HandleCoreAsync(GetIntercompanyShareholdingsQuery request, CancellationToken cancellationToken)
    {
        var (run, _) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        return IntercompanyRunSchedules.Shareholdings(run);
    }
}
