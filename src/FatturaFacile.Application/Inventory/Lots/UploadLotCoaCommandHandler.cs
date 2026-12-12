// <copyright file="UploadLotCoaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Handles <see cref="UploadLotCoaCommand"/>: the file goes to the document store under "lot-coa/{tenant}/{lot}".
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="storage">The file storage.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class UploadLotCoaCommandHandler(IRepository<StockLot> lots, SafetySheetFileStorage storage, ITenantProvider tenants, StockLotDtoBuilder builder)
    : IRequestHandler<UploadLotCoaCommand, StockLotDto>
{
    /// <inheritdoc/>
    public Task<StockLotDto> Handle(UploadLotCoaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var file = request.File ?? throw new ArgumentException("The command has no file.", nameof(request));
        return HandleCoreAsync(request, file, cancellationToken);
    }

    private async Task<StockLotDto> HandleCoreAsync(UploadLotCoaCommand command, SafetySheetFile file, CancellationToken cancellationToken)
    {
        var lot = await lots.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockLot), command.Id);
        var directory = string.Join('/', "lot-coa", tenants.TenantId?.ToString("D") ?? string.Empty, lot.Id.ToString("D"));
        var stored = await storage.SaveAsync(directory, file with { ContentType = LotCoaUploadRules.MimeTypeOf(file.FileName) }, cancellationToken).ConfigureAwait(false);
        lot.AttachCoa(stored.Path, stored.FileName, stored.MimeType, stored.SizeBytes);
        lot.SetCertification(
            command.CertificationScheme.HasValue ? command.CertificationScheme.Value : lot.CertificationScheme,
            lot.CertificationReference,
            command.CertificationDate.HasValue ? command.CertificationDate.Value : lot.CertificationDate,
            command.CoaReference.HasValue ? command.CoaReference.Value : lot.CoaReference,
            lot.BlockReason,
            lot.Notes);
        lots.Update(lot);
        return await builder.BuildOneAsync(lot, includeSerials: false, cancellationToken).ConfigureAwait(false);
    }
}
