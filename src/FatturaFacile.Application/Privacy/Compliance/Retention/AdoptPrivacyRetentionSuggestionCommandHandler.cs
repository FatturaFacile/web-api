// <copyright file="AdoptPrivacyRetentionSuggestionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Handles <see cref="AdoptPrivacyRetentionSuggestionCommand"/> (Laravel "RetentionSuggestions::adopt"): the policy is created
/// inactive unless the company activates it, and an existing policy is never overwritten.
/// </summary>
/// <param name="writer">The policy writer.</param>
/// <param name="policies">The policy repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AdoptPrivacyRetentionSuggestionCommandHandler(PrivacyRetentionPolicyWriter writer, IRepository<PrivacyRetentionPolicy> policies, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<AdoptPrivacyRetentionSuggestionCommand, PrivacyRetentionPolicyDto>
{
    /// <inheritdoc/>
    public Task<PrivacyRetentionPolicyDto> Handle(AdoptPrivacyRetentionSuggestionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrivacyRetentionPolicyDto> HandleCoreAsync(AdoptPrivacyRetentionSuggestionCommand request, CancellationToken cancellationToken)
    {
        var suggestion = PrivacySuggestedRetention.All.FirstOrDefault(s => string.Equals(s.EntryKey, request.EntryKey, StringComparison.Ordinal))
            ?? throw RequestValidationException.ForField(PrivacyRetentionPolicyWriter.EntryKeyField, $"There is no suggestion for [{request.EntryKey}].");
        if (await policies.AnyAsync(p => p.EntryKey == request.EntryKey, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField(PrivacyRetentionPolicyWriter.EntryKeyField, $"The company already has a policy for [{request.EntryKey}]: change it instead.");
        }

        var policy = await writer.SaveAsync(
            request.EntryKey,
            request.RetentionDays ?? suggestion.Days,
            request.Activate ?? false,
            "Adopted from the suggestion: " + suggestion.Rationale,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PrivacyRetentionPolicyDto>(policy);
    }
}
