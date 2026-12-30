// <copyright file="GetIntercompanyRunScopeValidationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyRunScopeValidationQuery"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="validator">The scope validator.</param>
public sealed class GetIntercompanyRunScopeValidationQueryHandler(
    IntercompanyRunAccess access,
    IntercompanyScopeValidator validator)
    : IRequestHandler<GetIntercompanyRunScopeValidationQuery, IntercompanyScopeValidationDto>
{
    /// <inheritdoc />
    public Task<IntercompanyScopeValidationDto> Handle(GetIntercompanyRunScopeValidationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyScopeValidationDto> HandleCoreAsync(GetIntercompanyRunScopeValidationQuery request, CancellationToken cancellationToken)
    {
        var (run, group) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        return await validator.ValidateAsync(group, run.FiscalPeriodId, cancellationToken).ConfigureAwait(false);
    }
}
