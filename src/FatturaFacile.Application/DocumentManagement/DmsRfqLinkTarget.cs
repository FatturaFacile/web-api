// <copyright file="DmsRfqLinkTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Links a document to a request for quotation.</summary>
/// <param name="rfqs">The requests for quotation.</param>
public sealed class DmsRfqLinkTarget(IRepository<Rfq> rfqs) : IDmsLinkTarget
{
    /// <inheritdoc/>
    public string Type => "rfq";

    /// <inheritdoc/>
    public async Task<string?> FindLabelAsync(Guid id, CancellationToken cancellationToken) =>
        (await rfqs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))?.RfqNumber;
}
