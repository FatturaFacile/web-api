// <copyright file="GetPrivacyRequestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Handles <see cref="GetPrivacyRequestQuery"/>.
/// </summary>
/// <param name="operatorService">The request operator.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetPrivacyRequestQueryHandler(PrivacyRequestOperator operatorService, PrivacyRequestAssembler assembler)
    : IRequestHandler<GetPrivacyRequestQuery, PrivacyDataSubjectRequestDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataSubjectRequestDto> Handle(GetPrivacyRequestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PrivacyDataSubjectRequestDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var found = await operatorService.FindAsync(id, cancellationToken).ConfigureAwait(false);
        return await assembler.ToDetailAsync(found, cancellationToken).ConfigureAwait(false);
    }
}
