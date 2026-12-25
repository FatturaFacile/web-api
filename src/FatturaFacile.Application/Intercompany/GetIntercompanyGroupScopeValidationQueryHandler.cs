// <copyright file="GetIntercompanyGroupScopeValidationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyGroupScopeValidationQuery"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="validator">The scope validator.</param>
public sealed class GetIntercompanyGroupScopeValidationQueryHandler(
    IntercompanyGroupScope scope,
    IntercompanyScopeValidator validator)
    : IRequestHandler<GetIntercompanyGroupScopeValidationQuery, IntercompanyScopeValidationDto>
{
    /// <inheritdoc />
    public Task<IntercompanyScopeValidationDto> Handle(GetIntercompanyGroupScopeValidationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyScopeValidationDto> HandleCoreAsync(GetIntercompanyGroupScopeValidationQuery request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        return await validator.ValidateAsync(group, request.FiscalPeriodId, cancellationToken).ConfigureAwait(false);
    }
}
