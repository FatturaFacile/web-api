// <copyright file="ConsignmentStockErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The failures of the consignment stock use cases.
/// </summary>
public static class ConsignmentStockErrors
{
    /// <summary>The agreement does not exist in the active company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException AgreementNotFound() =>
        new("consignment_agreement_not_found", "Agreement not found.", parameters: null);

    /// <summary>The lot does not exist in the active company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException LotNotFound() =>
        new("consignment_lot_not_found", "Lot position not found.", parameters: null);

    /// <summary>A lot named by a return is not open.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException LotNotOpen() =>
        new(ConsignmentViolations.CodePrefix + "LOT_NOT_OPEN", "The lot is not open.", parameters: null);

    /// <summary>A referenced record does not exist.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception.</returns>
    public static RequestValidationException UnknownReference(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return RequestValidationException.ForField(field, $"The selected {field.Replace('_', ' ')} is invalid.");
    }
}
