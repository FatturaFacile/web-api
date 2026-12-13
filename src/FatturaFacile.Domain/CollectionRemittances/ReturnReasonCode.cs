// <copyright file="ReturnReasonCode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>A reason a bank gives for an unpaid.</summary>
/// <param name="Code">The code of the source.</param>
/// <param name="Source">ISO, CBI or LSV.</param>
/// <param name="IsoEquivalent">The ISO 20022 reason.</param>
/// <param name="LabelKey">The translation key.</param>
/// <param name="IsCustomerFault">Whether the customer is at fault.</param>
/// <param name="IsRetryable">Whether the collection can be tried again.</param>
public sealed record ReturnReasonCode(string Code, string Source, string IsoEquivalent, string LabelKey, bool IsCustomerFault, bool IsRetryable);
