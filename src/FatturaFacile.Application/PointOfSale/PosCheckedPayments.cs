// <copyright file="PosCheckedPayments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The payments of a cart after the gift card and loyalty checks.</summary>
/// <param name="Payments">The payments.</param>
/// <param name="Conflicts">What could not be verified on a sale already made offline.</param>
public sealed record PosCheckedPayments(IReadOnlyList<PosPaymentInput> Payments, IReadOnlyList<PosConflictDto> Conflicts);
