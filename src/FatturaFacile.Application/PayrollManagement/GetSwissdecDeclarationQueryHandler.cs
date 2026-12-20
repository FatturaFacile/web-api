// <copyright file="GetSwissdecDeclarationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetSwissdecDeclarationQuery"/>.</summary>
/// <param name="declarations">The salary declarations.</param>
public sealed class GetSwissdecDeclarationQueryHandler(SwissdecDeclarations declarations) : IRequestHandler<GetSwissdecDeclarationQuery, SwissdecDeclarationDto>
{
    /// <inheritdoc/>
    public Task<SwissdecDeclarationDto> Handle(GetSwissdecDeclarationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return declarations.PresentAsync(request.Year!.Value, request.Version, cancellationToken);
    }
}
