// <copyright file="PayrollFilingKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The kinds of declaration to the authorities the payroll module builds.</summary>
public static class PayrollFilingKinds
{
    /// <summary>The annual tax certificate of the employees.</summary>
    public const string TaxCertificate = "certificazione_unica";

    /// <summary>The F24 payment form of a month.</summary>
    public const string F24 = "f24";

    /// <summary>The monthly social security declaration.</summary>
    public const string UniEmens = "uniemens";

    /// <summary>The tax code of the F24 line for the withholding tax on employment income.</summary>
    public const string WithholdingTaxCode = "1001";
}
