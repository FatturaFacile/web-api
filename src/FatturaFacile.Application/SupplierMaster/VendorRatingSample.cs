// <copyright file="VendorRatingSample.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The data the rating looked at.</summary>
/// <param name="ReceiptLines">The receipt lines.</param>
/// <param name="InvoiceMatchLines">The invoice matching lines.</param>
/// <param name="NcrCount">The non-conformity reports.</param>
public sealed record VendorRatingSample(int ReceiptLines, int InvoiceMatchLines, int NcrCount);
