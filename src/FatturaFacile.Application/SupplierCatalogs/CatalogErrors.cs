// <copyright file="CatalogErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The errors of the module; the codes are seeded translation keys.</summary>
public static class CatalogErrors
{
    /// <summary>Runs the missing operation.</summary>
    /// <param name="what">The what.</param>
    /// <returns>The result of the missing operation.</returns>
    public static EntityNotFoundException Missing(string what) =>
        new("supplier_catalog.errors." + what + "_not_found", "The requested record was not found.", parameters: null);

    /// <summary>Runs the invalid operation.</summary>
    /// <param name="code">The code.</param>
    /// <param name="field">The field.</param>
    /// <param name="message">The message.</param>
    /// <returns>The result of the invalid operation.</returns>
    public static RequestValidationException Invalid(string code, string field, string message) =>
        RequestValidationException.ForKey("supplier_catalog.errors." + code, field, message);
}
