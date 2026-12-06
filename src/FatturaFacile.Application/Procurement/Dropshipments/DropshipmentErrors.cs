// <copyright file="DropshipmentErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// The errors of the dropshipments: stable codes (translated under "problems.*") with their English messages.
/// </summary>
public static class DropshipmentErrors
{
    /// <summary>
    /// The code of a dropshipment that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string DropshipmentNotFound = "dropshipment_not_found";

    /// <summary>
    /// The code of a VAT scheme change refused to a user whose role does not decide on taxes.
    /// </summary>
    public const string VatOverrideForbidden = "dropshipment_vat_override_forbidden";

    /// <summary>
    /// Builds the error of a dropshipment that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException Missing() =>
        new(DropshipmentNotFound, "The dropshipment does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a VAT scheme change by a user who may not decide on taxes.
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException VatChangeForbidden() =>
        new(VatOverrideForbidden, "Only owners, administrators, accountants, CFOs and procurement managers can change the VAT scheme of a dropshipment.");
}
