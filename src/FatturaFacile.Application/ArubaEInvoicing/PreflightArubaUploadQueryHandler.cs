// <copyright file="PreflightArubaUploadQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="PreflightArubaUploadQuery"/>: an unknown kind is a 404, a file with problems is a result, not an error.</summary>
/// <param name="preflight">The checks of the file.</param>
public sealed class PreflightArubaUploadQueryHandler(ArubaUploadPreflight preflight) : IRequestHandler<PreflightArubaUploadQuery, ArubaPreflightDto>
{
    /// <inheritdoc/>
    public Task<ArubaPreflightDto> Handle(PreflightArubaUploadQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!ArubaUploadKinds.All.Contains(request.Kind, StringComparer.Ordinal))
        {
            throw ArubaErrors.UploadKindNotFound();
        }

        var check = preflight.Check(request.Kind, Path.GetFileName(request.FileName.AsSpan()).ToString(), request.Content!.Value, request.SkipExtraSchema, request.SenderVat);
        return Task.FromResult(new ArubaPreflightDto(check.Problems.Count == 0, check.Problems));
    }
}
