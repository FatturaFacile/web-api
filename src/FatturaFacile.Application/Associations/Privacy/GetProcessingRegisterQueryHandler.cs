// <copyright file="GetProcessingRegisterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Handles <see cref="GetProcessingRegisterQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="documents">The documents.</param>
public sealed class GetProcessingRegisterQueryHandler(
    AssociationCapabilityGate gate,
    PrivacyDocuments documents)
    : IRequestHandler<GetProcessingRegisterQuery, ProcessingRegisterDto>
{
    /// <inheritdoc/>
    public Task<ProcessingRegisterDto> Handle(GetProcessingRegisterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ProcessingRegisterDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        return await documents.RegisterAsync(cancellationToken).ConfigureAwait(false);
    }
}
