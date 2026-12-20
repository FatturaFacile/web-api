// <copyright file="SaveWageTypeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Creates a wage type, or changes the one in <see cref="Id"/>; the fields that are not sent keep their value.</summary>
public sealed record SaveWageTypeCommand : ICommand<PayrollWageTypeDto>, ITransactionalRequest
{
    /// <summary>Gets the wage type to change (null to create one).</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the kind.</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets a value indicating whether the AHV contributions are due.</summary>
    public Optional<bool?> SubjectToAhv { get; init; }

    /// <summary>Gets a value indicating whether the ALV contribution is due.</summary>
    public Optional<bool?> SubjectToAlv { get; init; }

    /// <summary>Gets a value indicating whether the UVG premium is due.</summary>
    public Optional<bool?> SubjectToUvg { get; init; }

    /// <summary>Gets a value indicating whether the daily sickness allowance premium is due.</summary>
    public Optional<bool?> SubjectToKtg { get; init; }

    /// <summary>Gets a value indicating whether the pension fund contribution is due.</summary>
    public Optional<bool?> SubjectToBvg { get; init; }

    /// <summary>Gets a value indicating whether the withholding tax is due.</summary>
    public Optional<bool?> SubjectToWithholdingTax { get; init; }

    /// <summary>Gets a value indicating whether the wage type is an irregular payment.</summary>
    public Optional<bool?> IsIrregular { get; init; }

    /// <summary>Gets the box of the salary certificate.</summary>
    public Optional<string?> CertificateBox { get; init; }

    /// <summary>Gets the position in the lists.</summary>
    public Optional<int?> SortOrder { get; init; }

    /// <summary>Gets a value indicating whether the wage type can be used.</summary>
    public Optional<bool?> IsActive { get; init; }
}
