// <copyright file="PreservationListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The grid columns of the lists of the preservation archive.</summary>
public static class PreservationListings
{
    /// <summary>Gets the columns of the preservation records.</summary>
    public static GridColumnMap<PreservationRecord> Records { get; } = new GridColumnMap<PreservationRecord>()
        .Add("id", x => x.Id)
        .Add("document_type", x => x.DocumentType)
        .Add("document_id", x => x.DocumentId)
        .Add("provider", x => x.Provider)
        .Add("status", x => x.Status)
        .Add("reference", x => x.Reference)
        .Add("content_sha256", x => x.ContentSha256)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the access log.</summary>
    public static GridColumnMap<PreservationAccessLog> AccessLogs { get; } = new GridColumnMap<PreservationAccessLog>()
        .Add("id", x => x.Id)
        .Add("package_id", x => x.PackageId)
        .Add("user_id", x => x.UserId)
        .Add("action", x => x.Action)
        .Add("ip_address", x => x.IpAddress)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the packages.</summary>
    public static GridColumnMap<PreservationPackage> Packages { get; } = new GridColumnMap<PreservationPackage>()
        .Add("id", x => x.Id)
        .Add("name", x => x.Name)
        .Add("document_class", x => x.DocumentClass)
        .Add("status", x => x.Status)
        .Add("period_from", x => x.PeriodFrom)
        .Add("period_to", x => x.PeriodTo)
        .Add("items_count", x => x.ItemsCount)
        .Add("total_bytes", x => x.TotalBytes)
        .Add("retention_years", x => x.RetentionYears)
        .Add("retention_source", x => x.RetentionSource)
        .Add("retention_until", x => x.RetentionUntil)
        .Add("package_hash", x => x.PackageHash)
        .Add("closed_at", x => x.ClosedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the preserved documents.</summary>
    public static GridColumnMap<PreservationItem> Items { get; } = new GridColumnMap<PreservationItem>()
        .Add("id", x => x.Id)
        .Add("package_id", x => x.PackageId)
        .Add("sequence", x => x.Sequence)
        .Add("document_class", x => x.DocumentClass)
        .Add("file_name", x => x.FileName)
        .Add("mime_type", x => x.MimeType)
        .Add("size", x => x.SizeBytes)
        .Add("sha256", x => x.Sha256)
        .Add("document_type", x => x.DocumentType)
        .Add("document_date", x => x.DocumentDate)
        .Add("document_number", x => x.DocumentNumber)
        .Add("counterpart_name", x => x.CounterpartName)
        .Add("counterpart_vat_number", x => x.CounterpartVatNumber)
        .Add("own_vat_number", x => x.OwnVatNumber)
        .Add("source_type", x => x.SourceType);

    /// <summary>Gets the columns of the signatures.</summary>
    public static GridColumnMap<DocumentSignature> Signatures { get; } = new GridColumnMap<DocumentSignature>()
        .Add("id", x => x.Id)
        .Add("document_type", x => x.DocumentType)
        .Add("document_id", x => x.DocumentId)
        .Add("driver", x => x.Driver)
        .Add("format", x => x.Format)
        .Add("content_sha256", x => x.ContentSha256)
        .Add("created_by", x => x.CreatedBy)
        .Add("created_at", x => x.CreatedAt);
}
