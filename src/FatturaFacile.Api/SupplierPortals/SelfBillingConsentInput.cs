// <copyright file="SelfBillingConsentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.SupplierPortals;

/// <summary>The explicit consent of the supplier.</summary>
/// <param name="Accepted">Must be true.</param>
public sealed record SelfBillingConsentInput(bool? Accepted);
