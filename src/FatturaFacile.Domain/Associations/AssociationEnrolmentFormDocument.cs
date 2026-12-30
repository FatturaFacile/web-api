// <copyright file="AssociationEnrolmentFormDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A document of an enrolment form ("assoc_enrolment_form_documents").
/// </summary>
public sealed class AssociationEnrolmentFormDocument : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The applicant must upload the file.</summary>
    public const string RequiredMode = "required";

    /// <summary>The applicant may upload the file.</summary>
    public const string OptionalMode = "optional";

    /// <summary>The file is only offered for download.</summary>
    public const string DownloadOnlyMode = "download_only";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the form identifier.</summary>
    public Guid FormId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the document mode.</summary>
    public string Mode { get; set; } = OptionalMode;

    /// <summary>Gets or sets the relative storage path of the template.</summary>
    public string? Path { get; set; }

    /// <summary>Gets or sets the template file name.</summary>
    public string? OriginalName { get; set; }

    /// <summary>Gets or sets the sort order.</summary>
    public int SortOrder { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
