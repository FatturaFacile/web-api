// <copyright file="ListRmaSourcesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// Handles <see cref="ListRmaSourcesQuery"/> (Laravel "RmaController@sources"): the latest sales of a customer with the window and
/// warranty state and the returnable quantity of every line.
/// </summary>
/// <param name="loader">The loader of the source sales.</param>
/// <param name="eligibility">The eligibility rules.</param>
public sealed class ListRmaSourcesQueryHandler(RmaSourceLoader loader, RmaEligibility eligibility) : IRequestHandler<ListRmaSourcesQuery, IReadOnlyList<RmaSourceDto>>
{
    private const int Limit = 20;

    /// <inheritdoc/>
    public Task<IReadOnlyList<RmaSourceDto>> Handle(ListRmaSourcesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Guid? Read(string? value) => Guid.TryParse(value, out var id) ? id : null;

    private async Task<IReadOnlyList<RmaSourceDto>> HandleCoreAsync(ListRmaSourcesQuery request, CancellationToken cancellationToken)
    {
        var type = string.IsNullOrWhiteSpace(request.Type) ? null : request.Type.Trim();
        var found = await loader.SearchAsync(Read(request.CustomerId), type, request.Search, Limit, cancellationToken).ConfigureAwait(false);
        var legalEntityId = Read(request.LegalEntityId);
        var described = new List<RmaSourceDto>(found.Count);
        foreach (var source in found)
        {
            described.Add(await eligibility.DescribeAsync(source, legalEntityId, cancellationToken).ConfigureAwait(false));
        }

        return described;
    }
}
