// <copyright file="AuditWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A company, a foreign one and the members that exercise the permissions of the audit ledger.
/// </summary>
/// <param name="Tenant">The company.</param>
/// <param name="Foreign">Another company.</param>
/// <param name="OwnerEmail">The owner.</param>
/// <param name="AuditorEmail">A member with "audit.view".</param>
/// <param name="ExporterEmail">A member with "audit.view" and "audit.export".</param>
/// <param name="VerifierEmail">A member with "audit.view" and "audit.verify".</param>
/// <param name="MemberEmail">A member without permissions.</param>
/// <param name="ForeignOwnerEmail">The owner of the other company.</param>
public sealed record AuditWorld(
    Guid Tenant,
    Guid Foreign,
    string OwnerEmail,
    string AuditorEmail,
    string ExporterEmail,
    string VerifierEmail,
    string MemberEmail,
    string ForeignOwnerEmail);
