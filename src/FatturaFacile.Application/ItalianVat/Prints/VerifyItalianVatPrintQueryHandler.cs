// <copyright file="VerifyItalianVatPrintQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat.Sections;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// Handles <see cref="VerifyItalianVatPrintQuery"/>: the print is intact when the hash and count match and no line was deleted.
/// </summary>
/// <param name="reader">The print reader.</param>
/// <param name="provider">The sectional provider.</param>
public sealed class VerifyItalianVatPrintQueryHandler(ItalianVatPrintReader reader, ItalianVatSectionProvider provider)
    : IRequestHandler<VerifyItalianVatPrintQuery, ItalianVatPrintVerificationDto>
{
    /// <inheritdoc/>
    public Task<ItalianVatPrintVerificationDto> Handle(VerifyItalianVatPrintQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatPrintVerificationDto> HandleCoreAsync(VerifyItalianVatPrintQuery query, CancellationToken cancellationToken)
    {
        var print = await reader.FindAsync(query.Id, cancellationToken).ConfigureAwait(false);
        var section = await provider.FindAsync(print.SectionId, cancellationToken).ConfigureAwait(false);
        var rows = await reader.ReadAsync(section, print.Id, includeDeleted: true, cancellationToken).ConfigureAwait(false);
        var actual = ItalianVatContentHash.Compute([.. rows.Select(r => r.Line)]);
        var intact = string.Equals(actual, print.ContentHash, StringComparison.Ordinal) && rows.Count == print.EntriesCount && !rows.Any(r => r.Deleted);
        return new ItalianVatPrintVerificationDto(intact, print.ContentHash, actual, print.EntriesCount, rows.Count);
    }
}
