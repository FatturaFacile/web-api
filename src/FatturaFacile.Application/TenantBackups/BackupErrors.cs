// <copyright file="BackupErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// The errors of the tenant backups; the codes are the keys "problems.{code}" of the translations.
/// </summary>
public static class BackupErrors
{
    /// <summary>The code of a backup that does not exist.</summary>
    public const string NotFound = "backup_not_found";

    /// <summary>The code of a download of a backup that is not completed.</summary>
    public const string NotReady = "backup_not_ready";

    /// <summary>The code of a backup whose archive is gone from the storage.</summary>
    public const string FileMissing = "backup_file_missing";

    /// <summary>The code of a deletion of a backup that is being generated.</summary>
    public const string InProgress = "backup_in_progress";

    /// <summary>The code of a restore of a backup that is not completed.</summary>
    public const string NotRestorable = "backup_not_restorable";

    /// <summary>The code of an archive that is not a readable ZIP (or cannot be decrypted).</summary>
    public const string UnreadableArchive = "backup_unreadable_archive";

    /// <summary>The code of an archive without a manifest.</summary>
    public const string MissingManifest = "backup_missing_manifest";

    /// <summary>The code of a manifest that is incomplete or altered.</summary>
    public const string InvalidManifest = "backup_invalid_manifest";

    /// <summary>The code of an archive that belongs to another tenant.</summary>
    public const string TenantMismatch = "backup_tenant_mismatch";

    /// <summary>The code of an archive without data.</summary>
    public const string MissingData = "backup_missing_data";

    /// <summary>The code of a data file whose checksum differs from the manifest.</summary>
    public const string ChecksumMismatch = "backup_checksum_mismatch";

    /// <summary>The code of a data file that is damaged.</summary>
    public const string InvalidData = "backup_invalid_data";

    /// <summary>The code of data for a table that does not exist.</summary>
    public const string UnknownTable = "backup_unknown_table";

    /// <summary>The code of a row count that differs from the manifest.</summary>
    public const string CountMismatch = "backup_count_mismatch";

    /// <summary>The code of an archive without a signature.</summary>
    public const string UnsignedArchive = "backup_unsigned_archive";

    /// <summary>The code of an archive whose signature is not valid.</summary>
    public const string InvalidSignature = "backup_invalid_signature";

    /// <summary>The code of a row that links a record of another tenant.</summary>
    public const string ForeignReference = "backup_foreign_reference";

    /// <summary>The code of a safety snapshot that could not be taken.</summary>
    public const string SnapshotFailed = "backup_snapshot_failed";

    /// <summary>Gets the error of a backup that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException Missing() => new(NotFound, "Backup not found.", parameters: null);

    /// <summary>Gets a refusal of an archive.</summary>
    /// <param name="code">The code.</param>
    /// <param name="message">The English message.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException Invalid(string code, string message) => new(code, message);

    /// <summary>Gets the refusal of a file that is not a readable ZIP.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException Unreadable() => Invalid(UnreadableArchive, "The file is not a readable ZIP archive.");

    /// <summary>Gets the refusal of a ZIP without manifest.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException NoManifest() => Invalid(MissingManifest, "The ZIP has no manifest.json.");

    /// <summary>Gets the refusal of a ZIP without signature.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException NoSignature() => Invalid(UnsignedArchive, "The ZIP does not carry the signature of this server.");

    /// <summary>Gets the refusal of a ZIP whose signature is not valid.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException BadSignature() => Invalid(InvalidSignature, "The signature is invalid: the ZIP has been altered or was not created by this server.");

    /// <summary>Gets the refusal of a manifest that is incomplete or altered.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException BadManifest() => Invalid(InvalidManifest, "The manifest is incomplete or has been altered.");

    /// <summary>Gets the refusal of a ZIP made for another tenant.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException OtherTenant() => Invalid(TenantMismatch, "The ZIP belongs to another organization.");

    /// <summary>Gets the refusal of a ZIP without data.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException NoData() => Invalid(MissingData, "The ZIP has no data.json.");

    /// <summary>Gets the refusal of a data file that does not match its checksum.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException BadChecksum() => Invalid(ChecksumMismatch, "The data file does not match the checksum of the manifest: it has been altered or is damaged.");

    /// <summary>Gets the refusal of a data file that is damaged.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException BadData() => Invalid(InvalidData, "The data file is damaged or not in the expected format.");

    /// <summary>Gets the refusal of row counts that differ from the manifest.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException BadCounts() => Invalid(CountMismatch, "The number of rows in the data file does not match the manifest.");

    /// <summary>Gets the refusal of a safety snapshot that failed.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException SnapshotRefused() => Invalid(SnapshotFailed, "The safety snapshot taken before the restore failed, so nothing was changed.");

    /// <summary>Gets the refusal of data for a table that does not exist.</summary>
    /// <param name="table">The table.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException UnknownTableRefused(string table) =>
        new(UnknownTable, "The ZIP contains data for an unknown table (:table).", new Dictionary<string, object?>(StringComparer.Ordinal) { ["table"] = table });

    /// <summary>Gets the refusal of a row that links a record of another tenant.</summary>
    /// <param name="table">The table.</param>
    /// <param name="column">The tenant column.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException ForeignReferenceRefused(string table, string? column) =>
        new(ForeignReference, "The ZIP links records to data outside the organization (:table.:column).", new Dictionary<string, object?>(StringComparer.Ordinal) { ["table"] = table, ["column"] = column });
}
