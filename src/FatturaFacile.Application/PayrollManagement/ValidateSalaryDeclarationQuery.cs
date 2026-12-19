// <copyright file="ValidateSalaryDeclarationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks a salary declaration: the document that is sent, or the one built for a year when none is sent.</summary>
public sealed record ValidateSalaryDeclarationQuery : IQuery<SalaryDeclarationValidationDto>
{
    /// <summary>Gets the year to build the declaration of, when no document is sent.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the document to check.</summary>
    public Optional<string?> Xml { get; init; }

    /// <summary>Gets the version of the layout of the built declaration, 6.0 when none.</summary>
    public Optional<string?> Version { get; init; }
}
