// <copyright file="LabelItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// One line of a label print request: a product and the number of labels to print for it.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The number of labels (1 to 500).</param>
public sealed record LabelItemInput(Guid? ProductId, int? Quantity);
