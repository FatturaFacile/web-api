// <copyright file="ArubaAsyncError.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>An error that Aruba reported after it accepted a file.</summary>
/// <param name="Code">The error code.</param>
/// <param name="Description">The description.</param>
public sealed record ArubaAsyncError(string Code, string Description);
