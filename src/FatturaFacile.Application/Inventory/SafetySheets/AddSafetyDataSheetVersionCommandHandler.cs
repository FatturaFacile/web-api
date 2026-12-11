// <copyright file="AddSafetyDataSheetVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Handles <see cref="AddSafetyDataSheetVersionCommand"/> (the legacy "SafetyDataSheetService::addVersion").
/// </summary>
/// <param name="sheets">The safety data sheets.</param>
/// <param name="versions">The sheet revisions.</param>
/// <param name="storage">The file storage.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class AddSafetyDataSheetVersionCommandHandler(
    IRepository<SafetyDataSheet> sheets,
    IRepository<SafetyDataSheetVersion> versions,
    SafetySheetFileStorage storage,
    ITenantProvider tenants)
    : IRequestHandler<AddSafetyDataSheetVersionCommand, SafetyDataSheetVersionDto>
{
    /// <inheritdoc/>
    public Task<SafetyDataSheetVersionDto> Handle(AddSafetyDataSheetVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var file = request.File ?? throw new ArgumentException("The command has no file.", nameof(request));
        return HandleCoreAsync(request, file, cancellationToken);
    }

    private async Task<SafetyDataSheetVersionDto> HandleCoreAsync(AddSafetyDataSheetVersionCommand command, SafetySheetFile file, CancellationToken cancellationToken)
    {
        var sheet = await sheets.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(SafetyDataSheet), command.Id);
        var sheetId = sheet.Id;
        var existing = await versions.ListAsync(v => v.SafetyDataSheetId == sheetId, cancellationToken).ConfigureAwait(false);
        var number = existing.Select(v => v.VersionNumber).DefaultIfEmpty(0).Max() + 1;
        var stored = await storage.SaveAsync(SafetySheetFileStorage.DirectoryOf(tenants.TenantId, sheet.Id), file, cancellationToken).ConfigureAwait(false);
        var version = new SafetyDataSheetVersion(sheet.Id, number);
        version.Describe(command.RevisionDate.Value!.Value, command.HazardClasses.Value!, command.SignalWord.Value, command.Notes.Value);
        version.AttachFile(stored.Path, stored.FileName, stored.MimeType, stored.SizeBytes);
        await versions.AddAsync(version, cancellationToken).ConfigureAwait(false);
        sheet.MakeCurrent(version.Id);
        sheets.Update(sheet);
        return SafetyDataSheetVersionDto.From(version);
    }
}
