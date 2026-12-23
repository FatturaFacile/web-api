// <copyright file="TaxEngineOssXmlFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>An exported XML file of a return ("tax_engine_oss_xml_files").</summary>
public sealed class TaxEngineOssXmlFile : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the file name.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Gets or sets the schema version.</summary>
    public string SchemaVersion { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 digest in lower case hexadecimal.</summary>
    public string Sha256Checksum { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the document passed the schema.</summary>
    public bool XsdValid { get; set; }

    /// <summary>Gets or sets the XML document.</summary>
    public string XmlPayload { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
