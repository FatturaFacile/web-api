// <copyright file="StockLot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A lot (batch) of a stock item (table "stock_lots"): dates, supplier, quarantine and compliance status, certification and
/// certificate of analysis references.
/// </summary>
/// <param name="stockItemId">The stock item.</param>
/// <param name="lotNumber">The lot number (at most 100 characters, unique per item and tenant).</param>
public sealed class StockLot(Guid stockItemId, string lotNumber) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a lot number.
    /// </summary>
    public const int LotNumberMaxLength = 100;

    /// <summary>
    /// The compliance status of a lot that may be used.
    /// </summary>
    public const string ComplianceReleased = "released";

    /// <summary>
    /// The compliance status of a lot held back for inspection.
    /// </summary>
    public const string ComplianceQuarantine = "quarantine";

    /// <summary>
    /// The compliance status of a lot blocked as a precaution.
    /// </summary>
    public const string ComplianceBlocked = "blocked";

    /// <summary>
    /// The compliance status of a lot past its expiration date.
    /// </summary>
    public const string ComplianceExpired = "expired";

    /// <summary>
    /// The compliance status of a recalled lot.
    /// </summary>
    public const string ComplianceRecalled = "recalled";

    /// <summary>
    /// The lot level of a lot of raw material.
    /// </summary>
    public const string LevelRawMaterial = "raw_material";

    /// <summary>
    /// The lot level of a lot of packaged goods.
    /// </summary>
    public const string LevelPackaged = "packaged";

    /// <summary>
    /// The compliance statuses a lot can have.
    /// </summary>
    public static readonly IReadOnlyList<string> ComplianceStatuses = [ComplianceReleased, ComplianceQuarantine, ComplianceBlocked, ComplianceExpired, ComplianceRecalled];

    /// <summary>
    /// The compliance statuses that forbid using the lot.
    /// </summary>
    public static readonly IReadOnlyList<string> RestrictedStatuses = [ComplianceQuarantine, ComplianceBlocked, ComplianceExpired, ComplianceRecalled];

    /// <summary>
    /// The statuses a lot can be blocked into.
    /// </summary>
    public static readonly IReadOnlyList<string> BlockStatuses = [ComplianceQuarantine, ComplianceBlocked];

    /// <summary>
    /// The lot levels.
    /// </summary>
    public static readonly IReadOnlyList<string> Levels = [LevelRawMaterial, LevelPackaged];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company the lot belongs to, if any.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the stock item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the catalogue product of the lot, if any.
    /// </summary>
    public Guid? ProductId { get; private set; }

    /// <summary>
    /// Gets the supplier contact of the lot, if any.
    /// </summary>
    public Guid? SupplierId { get; private set; }

    /// <summary>
    /// Gets the lot number.
    /// </summary>
    public string LotNumber { get; private set; } = lotNumber;

    /// <summary>
    /// Gets the lot level ("raw_material" or "packaged").
    /// </summary>
    public string LotLevel { get; private set; } = LevelRawMaterial;

    /// <summary>
    /// Gets the lot number of the supplier, if any.
    /// </summary>
    public string? SupplierLotNumber { get; private set; }

    /// <summary>
    /// Gets the manufacturing date, if known.
    /// </summary>
    public DateOnly? ManufacturingDate { get; private set; }

    /// <summary>
    /// Gets the production date (kept equal to the manufacturing date when only one of them is known).
    /// </summary>
    public DateOnly? ProductionDate { get; private set; }

    /// <summary>
    /// Gets the expiration date, if any.
    /// </summary>
    public DateOnly? ExpirationDate { get; private set; }

    /// <summary>
    /// Gets the best-before date, if any.
    /// </summary>
    public DateOnly? BestBeforeDate { get; private set; }

    /// <summary>
    /// Gets the date from which the lot should be removed from sale, if any.
    /// </summary>
    public DateOnly? RemovalAlertDate { get; private set; }

    /// <summary>
    /// Gets the serial number or SSCC of the lot, if any.
    /// </summary>
    public string? SerialOrSscc { get; private set; }

    /// <summary>
    /// Gets when the lot was received, if known.
    /// </summary>
    public DateTime? ReceivedAt { get; private set; }

    /// <summary>
    /// Gets when the lot was moved to quarantine by a stock move, if ever.
    /// </summary>
    public DateTime? QuarantinedAt { get; private set; }

    /// <summary>
    /// Gets why the lot was moved to quarantine, if it was.
    /// </summary>
    public string? QuarantineReason { get; private set; }

    /// <summary>
    /// Gets the quarantine bin the stock of the lot was moved to, if any.
    /// </summary>
    public Guid? QuarantineLocationId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the lot is in quarantine.
    /// </summary>
    public bool IsQuarantined { get; private set; }

    /// <summary>
    /// Gets the compliance status ("released", ...), or <see langword="null"/> when the lot is not under compliance control.
    /// </summary>
    public string? ComplianceStatus { get; private set; }

    /// <summary>
    /// Gets why the lot is blocked or quarantined, if it is.
    /// </summary>
    public string? BlockReason { get; private set; }

    /// <summary>
    /// Gets when the lot was blocked or quarantined, if it is.
    /// </summary>
    public DateTime? BlockedAt { get; private set; }

    /// <summary>
    /// Gets the user that blocked or quarantined the lot, if it is.
    /// </summary>
    public Guid? BlockedBy { get; private set; }

    /// <summary>
    /// Gets the certification scheme of the lot (organic, GMP, ...), if any.
    /// </summary>
    public string? CertificationScheme { get; private set; }

    /// <summary>
    /// Gets the certification reference, if any.
    /// </summary>
    public string? CertificationReference { get; private set; }

    /// <summary>
    /// Gets the certification date, if any.
    /// </summary>
    public DateOnly? CertificationDate { get; private set; }

    /// <summary>
    /// Gets the reference of the certificate of analysis, if any.
    /// </summary>
    public string? CoaReference { get; private set; }

    /// <summary>
    /// Gets the storage path of the uploaded certificate of analysis, if any.
    /// </summary>
    public string? CoaDocumentPath { get; private set; }

    /// <summary>
    /// Gets the original file name of the uploaded certificate of analysis, if any.
    /// </summary>
    public string? CoaOriginalName { get; private set; }

    /// <summary>
    /// Gets the MIME type of the uploaded certificate of analysis, if any.
    /// </summary>
    public string? CoaMimeType { get; private set; }

    /// <summary>
    /// Gets the size in bytes of the uploaded certificate of analysis, if any.
    /// </summary>
    public long? CoaSize { get; private set; }

    /// <summary>
    /// Gets the customs status of the stock while it is under customs supervision in a bonded warehouse.
    /// </summary>
    public string? CustomsStatus { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a certificate of analysis file was uploaded.
    /// </summary>
    public bool HasCoa => !string.IsNullOrEmpty(CoaDocumentPath);

    /// <summary>
    /// Gets the free notes of the lot.
    /// </summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Assigns the company of the lot.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records the customs status set by the bonded warehouse ledger.</summary>
    /// <param name="status">The customs status.</param>
    public void SetCustomsStatus(string? status) => CustomsStatus = status;

    /// <summary>
    /// Changes the lot number.
    /// </summary>
    /// <param name="newLotNumber">The new lot number.</param>
    public void Renumber(string newLotNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newLotNumber);
        LotNumber = newLotNumber;
    }

    /// <summary>
    /// Sets the dates and the origin of the lot.
    /// </summary>
    /// <param name="supplierLotNumber">The lot number of the supplier.</param>
    /// <param name="manufacturingDate">The manufacturing date.</param>
    /// <param name="expirationDate">The expiration date.</param>
    /// <param name="bestBeforeDate">The best-before date.</param>
    /// <param name="receivedAt">When the lot was received.</param>
    public void SetDates(string? supplierLotNumber, DateOnly? manufacturingDate, DateOnly? expirationDate, DateOnly? bestBeforeDate, DateTime? receivedAt)
    {
        SupplierLotNumber = supplierLotNumber;
        ManufacturingDate = manufacturingDate;
        ProductionDate ??= manufacturingDate;
        ExpirationDate = expirationDate;
        BestBeforeDate = bestBeforeDate;
        ReceivedAt = receivedAt;
    }

    /// <summary>
    /// Sets the quarantine and the compliance status of the lot.
    /// </summary>
    /// <param name="isQuarantined">Whether the lot is in quarantine.</param>
    /// <param name="complianceStatus">The compliance status.</param>
    public void SetStatus(bool isQuarantined, string? complianceStatus)
    {
        IsQuarantined = isQuarantined;
        ComplianceStatus = complianceStatus;
    }

    /// <summary>
    /// Sets the product, the supplier, the level and the serial or SSCC of the lot.
    /// </summary>
    /// <param name="productId">The catalogue product.</param>
    /// <param name="supplierId">The supplier contact.</param>
    /// <param name="lotLevel">The lot level.</param>
    /// <param name="serialOrSscc">The serial number or SSCC.</param>
    public void SetOrigin(Guid? productId, Guid? supplierId, string lotLevel, string? serialOrSscc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lotLevel);
        ProductId = productId;
        SupplierId = supplierId;
        LotLevel = lotLevel;
        SerialOrSscc = serialOrSscc;
    }

    /// <summary>
    /// Sets the manufacturing, production and removal alert dates, keeping the manufacturing and production dates in step: when
    /// only one of them is known the other takes its value.
    /// </summary>
    /// <param name="manufacturingDate">The manufacturing date.</param>
    /// <param name="productionDate">The production date.</param>
    /// <param name="removalAlertDate">The removal alert date.</param>
    public void SetProductionDates(DateOnly? manufacturingDate, DateOnly? productionDate, DateOnly? removalAlertDate)
    {
        ManufacturingDate = manufacturingDate ?? productionDate;
        ProductionDate = productionDate ?? manufacturingDate;
        RemovalAlertDate = removalAlertDate;
    }

    /// <summary>
    /// Attaches the file of the certificate of analysis; an earlier file is replaced.
    /// </summary>
    /// <param name="path">The storage path.</param>
    /// <param name="originalName">The original file name.</param>
    /// <param name="mimeType">The MIME type.</param>
    /// <param name="size">The size in bytes.</param>
    public void AttachCoa(string path, string originalName, string mimeType, long size)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentException.ThrowIfNullOrWhiteSpace(originalName);
        ArgumentException.ThrowIfNullOrWhiteSpace(mimeType);
        CoaDocumentPath = path;
        CoaOriginalName = originalName;
        CoaMimeType = mimeType;
        CoaSize = size;
    }

    /// <summary>
    /// Sets the certification and certificate of analysis references, the block reason and the notes.
    /// </summary>
    /// <param name="scheme">The certification scheme.</param>
    /// <param name="reference">The certification reference.</param>
    /// <param name="date">The certification date.</param>
    /// <param name="coaReference">The certificate of analysis reference.</param>
    /// <param name="blockReason">The block reason.</param>
    /// <param name="notes">The notes.</param>
    public void SetCertification(string? scheme, string? reference, DateOnly? date, string? coaReference, string? blockReason, string? notes)
    {
        CertificationScheme = scheme;
        CertificationReference = reference;
        CertificationDate = date;
        CoaReference = coaReference;
        BlockReason = blockReason;
        Notes = notes;
    }

    /// <summary>
    /// Sets the compliance status the way the legacy model does: a status decides the quarantine flag, a flag alone decides the
    /// status, and a lot with neither is released.
    /// </summary>
    /// <param name="isQuarantined">The quarantine flag when the client sent it, otherwise <see langword="null"/>.</param>
    /// <param name="complianceStatus">The compliance status when the client sent it, otherwise <see langword="null"/>.</param>
    public void Classify(bool? isQuarantined, string? complianceStatus)
    {
        if (!string.IsNullOrEmpty(complianceStatus))
        {
            ComplianceStatus = complianceStatus;
            IsQuarantined = RestrictedStatuses.Contains(complianceStatus, StringComparer.Ordinal);
        }
        else if (isQuarantined is { } flag)
        {
            IsQuarantined = flag;
            ComplianceStatus = flag ? ComplianceQuarantine : ComplianceReleased;
        }
        else if (string.IsNullOrEmpty(ComplianceStatus))
        {
            ComplianceStatus = IsQuarantined ? ComplianceQuarantine : ComplianceReleased;
        }
    }

    /// <summary>
    /// Blocks or quarantines the lot.
    /// </summary>
    /// <param name="status">The restricted status ("quarantine" or "blocked").</param>
    /// <param name="reason">The reason, or <see langword="null"/> to keep the previous one.</param>
    /// <param name="userId">The user that blocked the lot.</param>
    /// <param name="now">The current UTC time.</param>
    public void Block(string status, string? reason, Guid? userId, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        IsQuarantined = true;
        ComplianceStatus = status;
        BlockReason = reason ?? BlockReason;
        BlockedAt = now;
        BlockedBy = userId;
    }

    /// <summary>
    /// Releases the lot and clears the block.
    /// </summary>
    /// <param name="reason">The release reason, appended to the notes, or <see langword="null"/>.</param>
    public void Release(string? reason)
    {
        IsQuarantined = false;
        ComplianceStatus = ComplianceReleased;
        BlockReason = null;
        BlockedAt = null;
        BlockedBy = null;
        if (!string.IsNullOrEmpty(reason))
        {
            Notes = string.IsNullOrEmpty(Notes) ? $"[Released] {reason}" : $"{Notes}\n[Released] {reason}";
        }
    }

    /// <summary>
    /// Gets the compliance status the lot has on a date: a released lot past its expiration date is expired.
    /// </summary>
    /// <param name="today">The date to judge on.</param>
    /// <returns>The effective compliance status.</returns>
    public string EffectiveComplianceStatus(DateOnly today)
    {
        var status = ComplianceStatus;
        if (string.IsNullOrEmpty(status))
        {
            status = IsQuarantined ? ComplianceQuarantine : ComplianceReleased;
        }

        return string.Equals(status, ComplianceReleased, StringComparison.Ordinal) && ExpirationDate is { } expiry && expiry < today ? ComplianceExpired : status;
    }

    /// <summary>
    /// Records that the stock of the lot was moved to a quarantine bin.
    /// </summary>
    /// <param name="locationId">The quarantine bin.</param>
    /// <param name="reason">Why the stock was moved.</param>
    /// <param name="now">The current UTC time.</param>
    public void MoveToQuarantine(Guid? locationId, string? reason, DateTime now)
    {
        QuarantineLocationId = locationId;
        QuarantineReason = reason;
        QuarantinedAt = now;
    }

    /// <summary>
    /// Marks the lot as expired and quarantined once its stock was moved out of the pickable stock; the first quarantine date and
    /// reason are kept when the lot had them already.
    /// </summary>
    /// <param name="locationId">The scrap bin the stock was moved to, if any.</param>
    /// <param name="reason">Why the stock was moved.</param>
    /// <param name="now">The current UTC time.</param>
    public void Expire(Guid? locationId, string reason, DateTime now)
    {
        ComplianceStatus = ComplianceExpired;
        IsQuarantined = true;
        QuarantinedAt ??= now;
        QuarantineReason ??= reason;
        QuarantineLocationId = locationId ?? QuarantineLocationId;
    }
}
