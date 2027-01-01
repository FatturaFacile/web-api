// <copyright file="SupplierBankChangeNoticeKind.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>What happened to a bank detail change the supplier is told about.</summary>
public enum SupplierBankChangeNoticeKind
{
    /// <summary>A change was asked for.</summary>
    Requested = 0,

    /// <summary>The change was approved and the account on file replaced.</summary>
    Approved = 1,

    /// <summary>The change was refused.</summary>
    Rejected = 2,
}
