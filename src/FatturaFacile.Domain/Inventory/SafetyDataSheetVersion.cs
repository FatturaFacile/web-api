// <copyright file="SafetyDataSheetVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A revision of a safety data sheet (table "safety_data_sheet_versions"): the uploaded file, the revision date and the hazard classes
/// as written on the sheet.
/// </summary>
/// <param name="safetyDataSheetId">The sheet.</param>
/// <param name="versionNumber">The revision number (1 for the first file).</param>
public sealed class SafetyDataSheetVersion(Guid safetyDataSheetId, int versionNumber) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a hazard class.
    /// </summary>
    public const int HazardClassMaxLength = 100;

    /// <summary>
    /// The maximum length of the signal word.
    /// </summary>
    public const int SignalWordMaxLength = 50;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the sheet.
    /// </summary>
    public Guid SafetyDataSheetId { get; } = safetyDataSheetId;

    /// <summary>
    /// Gets the revision number.
    /// </summary>
    public int VersionNumber { get; } = versionNumber;

    /// <summary>
    /// Gets the revision date written on the sheet.
    /// </summary>
    public DateOnly RevisionDate { get; private set; }

    /// <summary>
    /// Gets the hazard classes as written on the sheet.
    /// </summary>
    public IReadOnlyList<string> HazardClasses { get; private set; } = [];

    /// <summary>
    /// Gets the signal word ("Danger", "Warning"), if any.
    /// </summary>
    public string? SignalWord { get; private set; }

    /// <summary>
    /// Gets the notes, if any.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets where the file is kept in the file store.
    /// </summary>
    public string StoragePath { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the name of the uploaded file.
    /// </summary>
    public string OriginalName { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the MIME type of the file.
    /// </summary>
    public string MimeType { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the size of the file in bytes.
    /// </summary>
    public long Size { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Describes the revision.
    /// </summary>
    /// <param name="revisionDate">The revision date.</param>
    /// <param name="hazardClasses">The hazard classes.</param>
    /// <param name="signalWord">The signal word.</param>
    /// <param name="notes">The notes.</param>
    public void Describe(DateOnly revisionDate, IReadOnlyList<string> hazardClasses, string? signalWord, string? notes)
    {
        ArgumentNullException.ThrowIfNull(hazardClasses);
        RevisionDate = revisionDate;
        HazardClasses = [.. hazardClasses];
        SignalWord = signalWord;
        Notes = notes;
    }

    /// <summary>
    /// Records the stored file.
    /// </summary>
    /// <param name="storagePath">Where the file is kept.</param>
    /// <param name="originalName">The name of the uploaded file.</param>
    /// <param name="mimeType">The MIME type.</param>
    /// <param name="size">The size in bytes.</param>
    public void AttachFile(string storagePath, string originalName, string mimeType, long size)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(storagePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(originalName);
        ArgumentException.ThrowIfNullOrWhiteSpace(mimeType);
        StoragePath = storagePath;
        OriginalName = originalName;
        MimeType = mimeType;
        Size = size;
    }
}
