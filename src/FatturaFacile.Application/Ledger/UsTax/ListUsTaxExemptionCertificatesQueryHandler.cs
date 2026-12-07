// <copyright file="ListUsTaxExemptionCertificatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="ListUsTaxExemptionCertificatesQuery"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="certificates">The certificate repository.</param>
public sealed class ListUsTaxExemptionCertificatesQueryHandler(LedgerAccountingAccess access, IRepository<UsTaxExemptionCertificate> certificates)
    : IRequestHandler<ListUsTaxExemptionCertificatesQuery, IReadOnlyList<UsTaxExemptionCertificateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<UsTaxExemptionCertificateDto>> Handle(ListUsTaxExemptionCertificatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<UsTaxExemptionCertificateDto>> HandleCoreAsync(ListUsTaxExemptionCertificatesQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var contact = request.ContactId;
        var state = string.IsNullOrWhiteSpace(request.State) ? null : request.State.Trim().ToUpperInvariant();
        var rows = await certificates.ListAsync(c => (contact == null || c.ContactId == contact) && (state == null || c.State == state), cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(c => c.State, StringComparer.Ordinal).ThenBy(c => c.IssuedOn).Select(UsTaxExemptionCertificateDto.From)];
    }
}
