// <copyright file="GetIntercompanyNettingRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyNettingRunQuery"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetIntercompanyNettingRunQueryHandler(IntercompanyNettingAccess access, IntercompanyNettingPresenter presenter)
    : IRequestHandler<GetIntercompanyNettingRunQuery, IntercompanyNettingRunDto>
{
    /// <inheritdoc />
    public Task<IntercompanyNettingRunDto> Handle(GetIntercompanyNettingRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyNettingRunDto> HandleCoreAsync(GetIntercompanyNettingRunQuery request, CancellationToken cancellationToken)
    {
        var run = await access.GetAsync(request.Id, expectedVersion: null, cancellationToken).ConfigureAwait(false);
        return await presenter.RunAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
