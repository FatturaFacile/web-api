// <copyright file="ResponsibilityCenterErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>The refusals of the responsibility center accounting; the codes are those of the "rc.error" keys of the frontend.</summary>
public static class ResponsibilityCenterErrors
{
    private const string CenterNotFoundCode = "center_not_found";

    private const string CenterNotFoundMessage = "Responsibility center not found.";

    /// <summary>The addressed center does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException CenterNotFound() => new(CenterNotFoundCode, CenterNotFoundMessage, parameters: null);

    /// <summary>A transfer names a center that does not exist.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException UnknownTransferCenter() => new(CenterNotFoundCode, CenterNotFoundMessage);

    /// <summary>The transfer does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException TransferNotFound() => new("internal_transfer_not_found", "Internal transfer not found.", parameters: null);

    /// <summary>The parent does not exist or is the center itself.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException InvalidParent() => new("invalid_parent", "The parent center is not valid.");

    /// <summary>The parent is a descendant of the center.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException Cycle() =>
        new("center_cycle", "A center cannot be the child of itself or of one of its descendants.");

    /// <summary>A delete of a center with children.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException HasChildren() =>
        new("center_has_children", "The center has child centers: move or delete them first.");

    /// <summary>A delete of a center with transfers.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException HasTransfers() =>
        new("center_has_transfers", "The center has recorded internal transfers and cannot be deleted.");

    /// <summary>A transfer from a center to itself.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException SameCenter() =>
        new("same_center_transfer", "The supplying and the receiving center must differ.");

    /// <summary>A transfer price rule without a price.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException TransferPriceRequired() => new("transfer_price_required", "Enter the transfer price per unit.");
}
