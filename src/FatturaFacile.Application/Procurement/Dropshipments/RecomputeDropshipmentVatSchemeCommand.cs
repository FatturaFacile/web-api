// <copyright file="RecomputeDropshipmentVatSchemeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Determines the VAT scheme of a dropshipment again from the countries involved, discarding a manual override.
/// </summary>
/// <param name="Id">The dropshipment.</param>
public sealed record RecomputeDropshipmentVatSchemeCommand(Guid Id) : ICommand<DropshipmentDto>, ITransactionalRequest;
