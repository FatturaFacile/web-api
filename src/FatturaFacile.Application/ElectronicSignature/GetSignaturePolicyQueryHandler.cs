// <copyright file="GetSignaturePolicyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="GetSignaturePolicyQuery"/>.</summary>
/// <param name="resolver">The policy resolver.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetSignaturePolicyQueryHandler(SignaturePolicyResolver resolver, IMapper mapper)
    : IRequestHandler<GetSignaturePolicyQuery, SignaturePolicyDto>
{
    /// <inheritdoc/>
    public Task<SignaturePolicyDto> Handle(GetSignaturePolicyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignaturePolicyDto> HandleCoreAsync(GetSignaturePolicyQuery request, CancellationToken cancellationToken)
    {
        var policy = await resolver.ResolveAsync(request.DocumentType!, request.Amount, cancellationToken).ConfigureAwait(false);
        return new SignaturePolicyDto(policy.MinimumLevel, policy.Template is null ? null : mapper.Map<SignatureTemplateDto>(policy.Template));
    }
}
