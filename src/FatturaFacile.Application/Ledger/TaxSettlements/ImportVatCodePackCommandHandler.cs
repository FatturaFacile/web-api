// <copyright file="ImportVatCodePackCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Handles <see cref="ImportVatCodePackCommand"/>: needs accounting access (Laravel policy "manageSettings"); a country without a
/// pack is a 404.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="codes">The VAT code repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportVatCodePackCommandHandler(LedgerAccountingAccess access, IRepository<LedgerVatCode> codes, IUnitOfWork unitOfWork)
    : IRequestHandler<ImportVatCodePackCommand, VatCodePackImportDto>
{
    /// <inheritdoc/>
    public Task<VatCodePackImportDto> Handle(ImportVatCodePackCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VatCodePackImportDto> HandleCoreAsync(ImportVatCodePackCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var pack = VatCodePackCatalog.Find(request.Country) ?? throw TaxSettlementErrors.UnknownCodePack(request.Country);
        var have = (await codes.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Select(c => c.Code).ToHashSet(StringComparer.Ordinal);
        var created = 0;
        foreach (var definition in pack.Codes.Where(d => !have.Contains(d.Code)))
        {
            var code = new LedgerVatCode(definition.Code, definition.Description, pack.Country, definition.Rate);
            code.SetTreatment(definition.Nature, definition.IsSplitPayment, definition.IsReverseCharge, sssRatePercent: null, definition.EstvBox);
            await codes.AddAsync(code, cancellationToken).ConfigureAwait(false);
            created++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new VatCodePackImportDto(pack.Country, created, pack.Codes.Count - created, pack.Codes.Count);
    }
}
