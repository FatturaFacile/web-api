// <copyright file="ListPrivacyRetentionPoliciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Handles <see cref="ListPrivacyRetentionPoliciesQuery"/>.
/// </summary>
/// <param name="policies">The policy repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPrivacyRetentionPoliciesQueryHandler(IRepository<PrivacyRetentionPolicy> policies, IMapper mapper)
    : IRequestHandler<ListPrivacyRetentionPoliciesQuery, PrivacyRetentionPoliciesDto>
{
    /// <inheritdoc/>
    public Task<PrivacyRetentionPoliciesDto> Handle(ListPrivacyRetentionPoliciesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PrivacyRetentionPoliciesDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return new PrivacyRetentionPoliciesDto(
            [.. rows.OrderBy(p => p.EntryKey, StringComparer.Ordinal).Select(mapper.Map<PrivacyRetentionPolicyDto>)],
            [.. PersonalDataRegistry.Entries.Where(e => e.SupportsRetentionPolicy).Select(e => new PrivacyAvailableTableDto(e.Table, e.Label, e.PersonalColumns, e.AgeColumn))]);
    }
}
