// <copyright file="OssReturnStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Finds the returns of the company and presents them with their lines.</summary>
/// <param name="returns">The returns.</param>
/// <param name="lines">The lines.</param>
/// <param name="mapper">The mapper.</param>
public sealed class OssReturnStore(IRepository<TaxEngineOssReturn> returns, IRepository<TaxEngineOssReturnLine> lines, IMapper mapper)
{
    /// <summary>Gets a return of the company.</summary>
    /// <param name="id">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked return.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The return does not exist.</exception>
    public async Task<TaxEngineOssReturn> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await returns.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found ? found : throw TaxEngineErrors.ReturnNotFound();

    /// <summary>Gets the lines of a return by country, category and rate.</summary>
    /// <param name="returnId">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<TaxEngineOssReturnLine>> LinesAsync(Guid returnId, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => l.OssReturnId == returnId, cancellationToken).ConfigureAwait(false);
        return Ordered(rows);
    }

    /// <summary>Presents a return.</summary>
    /// <param name="row">The return.</param>
    /// <param name="rows">Its lines.</param>
    /// <returns>The return with its lines.</returns>
    public OssReturnDto Present(TaxEngineOssReturn row, IEnumerable<TaxEngineOssReturnLine> rows)
    {
        var dto = mapper.Map<OssReturnDto>(row);
        dto.Lines = [.. Ordered(rows).Select(mapper.Map<OssReturnLineDto>)];
        return dto;
    }

    /// <summary>Presents a return with its stored lines.</summary>
    /// <param name="row">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return with its lines.</returns>
    public Task<OssReturnDto> PresentAsync(TaxEngineOssReturn row, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        return PresentCoreAsync(row, cancellationToken);
    }

    private static List<TaxEngineOssReturnLine> Ordered(IEnumerable<TaxEngineOssReturnLine> rows) =>
        [.. rows.OrderBy(l => l.CountryIso2, StringComparer.Ordinal).ThenBy(l => l.TaxCategory, StringComparer.Ordinal).ThenBy(l => l.VatRateApplied)];

    private async Task<OssReturnDto> PresentCoreAsync(TaxEngineOssReturn row, CancellationToken cancellationToken) =>
        Present(row, await LinesAsync(row.Id, cancellationToken).ConfigureAwait(false));
}
