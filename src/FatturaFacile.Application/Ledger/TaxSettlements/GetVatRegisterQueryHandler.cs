// <copyright file="GetVatRegisterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Handles <see cref="GetVatRegisterQuery"/>: needs accounting access (Laravel policy "viewRegisters"); an unknown register type is a 404.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="book">The register book.</param>
public sealed class GetVatRegisterQueryHandler(LedgerAccountingAccess access, VatRegisterBook book)
    : IRequestHandler<GetVatRegisterQuery, VatRegisterOutcome>
{
    /// <inheritdoc/>
    public Task<VatRegisterOutcome> Handle(GetVatRegisterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VatRegisterOutcome> HandleCoreAsync(GetVatRegisterQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        if (!VatRegisterTypes.All.Contains(request.Type, StringComparer.Ordinal))
        {
            throw TaxSettlementErrors.UnknownRegister(request.Type);
        }

        var first = request.From.GetValueOrDefault();
        var last = request.To.GetValueOrDefault();
        var register = await book.BuildAsync(request.Type, first, last, cancellationToken).ConfigureAwait(false);
        var file = string.Equals(request.Format, GetVatRegisterQuery.CsvFormat, StringComparison.Ordinal)
            ? VatRegisterCsvWriter.Write(request.Type, register, first, last)
            : null;
        return new VatRegisterOutcome(register, file);
    }
}
