// <copyright file="SavePrivacyRetentionPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Handles <see cref="SavePrivacyRetentionPolicyCommand"/>.
/// </summary>
/// <param name="writer">The policy writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SavePrivacyRetentionPolicyCommandHandler(PrivacyRetentionPolicyWriter writer, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SavePrivacyRetentionPolicyCommand, PrivacyRetentionPolicyDto>
{
    /// <inheritdoc/>
    public Task<PrivacyRetentionPolicyDto> Handle(SavePrivacyRetentionPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrivacyRetentionPolicyDto> HandleCoreAsync(SavePrivacyRetentionPolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await writer.SaveAsync(request.EntryKey, request.RetentionDays!.Value, request.IsActive ?? true, request.LegalBasisNote, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PrivacyRetentionPolicyDto>(policy);
    }
}
