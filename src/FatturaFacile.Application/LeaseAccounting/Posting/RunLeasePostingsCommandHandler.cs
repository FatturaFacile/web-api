// <copyright file="RunLeasePostingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Posting;

/// <summary>Handles <see cref="RunLeasePostingsCommand"/>: a lease the ledger refuses is reported and does not stop the others.</summary>
/// <param name="access">The posting permission.</param>
/// <param name="contracts">The leases.</param>
/// <param name="periods">The period poster.</param>
public sealed class RunLeasePostingsCommandHandler(LeaseAccess access, IRepository<LeaseContract> contracts, LeasePeriodPoster periods)
    : IRequestHandler<RunLeasePostingsCommand, IReadOnlyList<LeaseRunResultDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LeaseRunResultDto>> Handle(RunLeasePostingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LeaseRunResultDto>> HandleCoreAsync(RunLeasePostingsCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureCanPostAsync(cancellationToken).ConfigureAwait(false);
        var active = await contracts.ListAsync(c => c.Status == LeaseCatalog.Active && c.Exemption == LeaseCatalog.NoExemption, cancellationToken).ConfigureAwait(false);
        var targets = active.OrderBy(c => c.Number, StringComparer.Ordinal).Select(c => (c.Id, c.Number)).ToList();
        var results = new List<LeaseRunResultDto>(targets.Count);
        foreach (var (id, number) in targets)
        {
            var posted = new List<LeasePostingDto>();
            string? error = null;
            try
            {
                await periods.PostThroughAsync(id, request.ThroughDate.Value!.Value, posted, cancellationToken).ConfigureAwait(false);
            }
            catch (RequestValidationException exception)
            {
                error = PostingRefusal.Reason(exception);
            }
            catch (DomainException exception)
            {
                error = exception.Message;
            }

            results.Add(new LeaseRunResultDto(id, number, posted.Count, error));
        }

        return results;
    }
}
