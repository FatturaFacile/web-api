// <copyright file="GetSwissdecReadinessQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetSwissdecReadinessQuery"/>.</summary>
/// <param name="declarations">The salary declarations.</param>
public sealed class GetSwissdecReadinessQueryHandler(SwissdecDeclarations declarations) : IRequestHandler<GetSwissdecReadinessQuery, SwissdecReadinessDto>
{
    /// <inheritdoc/>
    public Task<SwissdecReadinessDto> Handle(GetSwissdecReadinessQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return declarations.CheckAsync(request.Year!.Value, request.Version, cancellationToken);
    }
}
