// <copyright file="CmmsReorderNotice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Tells that a spare part waits for the approval of a reorder.</summary>
/// <param name="RequestId">The request.</param>
/// <param name="Number">The number of the request.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity to buy.</param>
/// <param name="OnHand">The stock on hand.</param>
/// <param name="Trigger">What raised the request.</param>
public sealed record CmmsReorderNotice(Guid RequestId, string Number, Guid ProductId, decimal Quantity, decimal OnHand, string Trigger);
