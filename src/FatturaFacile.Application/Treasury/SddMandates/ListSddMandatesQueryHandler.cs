// <copyright file="ListSddMandatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Reads the mandates.</summary>
/// <param name="mandates">The mandates.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSddMandatesQueryHandler(IRepository<SddMandate> mandates, IMapper mapper) : IRequestHandler<ListSddMandatesQuery, IReadOnlyList<SddMandateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SddMandateDto>> Handle(ListSddMandatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Keeps(string? wanted, string actual) => wanted is null || string.Equals(wanted, actual, StringComparison.Ordinal);

    private async Task<IReadOnlyList<SddMandateDto>> HandleCoreAsync(ListSddMandatesQuery request, CancellationToken cancellationToken)
    {
        var status = string.IsNullOrWhiteSpace(request.Status) ? null : request.Status;
        var scheme = string.IsNullOrWhiteSpace(request.Scheme) ? null : request.Scheme;
        Guid? customer = null;
        if (!string.IsNullOrWhiteSpace(request.CustomerId))
        {
            // A customer that is not an identifier matches nothing.
            customer = Guid.TryParse(request.CustomerId, out var parsed) ? parsed : Guid.Empty;
        }

        var rows = await mandates.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var kept = rows
            .Where(m => Keeps(status, m.Status) && Keeps(scheme, m.Scheme) && (customer is null || m.CustomerId == customer))
            .OrderByDescending(m => m.SignatureDate)
            .ThenByDescending(m => m.Id)
            .ToList();
        return mapper.Map<IReadOnlyList<SddMandateDto>>(kept);
    }
}
