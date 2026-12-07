// <copyright file="Iso20022FileType.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// The kind of an uploaded ISO 20022 file.
/// </summary>
public enum Iso20022FileType
{
    /// <summary>
    /// A bank statement or notification (camt.053, camt.054) or anything else the statement import decides on.
    /// </summary>
    Statement = 0,

    /// <summary>
    /// A payment status report (pain.002).
    /// </summary>
    StatusReport = 1,

    /// <summary>
    /// A credit transfer initiation (pain.001): a file the bank receives, not one it sends.
    /// </summary>
    PaymentInitiation = 2,
}
