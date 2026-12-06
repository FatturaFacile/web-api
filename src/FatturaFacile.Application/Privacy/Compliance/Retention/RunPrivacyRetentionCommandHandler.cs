// <copyright file="RunPrivacyRetentionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Handles <see cref="RunPrivacyRetentionCommand"/> (Laravel "PrivacyRetentionService::runForTenant").
/// </summary>
/// <param name="policies">The policy repository.</param>
/// <param name="runner">The retention runner.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RunPrivacyRetentionCommandHandler(IRepository<PrivacyRetentionPolicy> policies, PrivacyRetentionRunner runner, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<RunPrivacyRetentionCommand, IReadOnlyList<PrivacyRetentionRunDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PrivacyRetentionRunDto>> Handle(RunPrivacyRetentionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PrivacyRetentionRunDto>> HandleCoreAsync(RunPrivacyRetentionCommand request, CancellationToken cancellationToken)
    {
        var entryKey = string.IsNullOrEmpty(request.EntryKey) ? null : request.EntryKey;
        var rows = await policies.ListAsync(p => p.IsActive && (entryKey == null || p.EntryKey == entryKey), cancellationToken).ConfigureAwait(false);
        List<PrivacyRetentionRun> executed = [];
        foreach (var policy in rows.OrderBy(p => p.EntryKey, StringComparer.Ordinal))
        {
            executed.Add(await runner.RunAsync(policy, request.DryRun ?? true, cancellationToken).ConfigureAwait(false));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. executed.Select(mapper.Map<PrivacyRetentionRunDto>)];
    }
}
