// <copyright file="GetIntercompanyCashFlowQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyCashFlowQuery"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="cashFlows">The cash flow.</param>
public sealed class GetIntercompanyCashFlowQueryHandler(
    IntercompanyRunAccess access,
    IntercompanyCashFlows cashFlows)
    : IRequestHandler<GetIntercompanyCashFlowQuery, IntercompanyCashFlowDto>
{
    /// <inheritdoc />
    public Task<IntercompanyCashFlowDto> Handle(GetIntercompanyCashFlowQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyCashFlowDto> HandleCoreAsync(GetIntercompanyCashFlowQuery request, CancellationToken cancellationToken)
    {
        var (run, group) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        return await cashFlows.BuildAsync(run, group, cancellationToken).ConfigureAwait(false);
    }
}
