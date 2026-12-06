// <copyright file="CreateDropshipmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Places the supplier order of a dropship sales order.
/// </summary>
/// <param name="Input">The validated request.</param>
public sealed record CreateDropshipmentCommand(DropshipmentInput Input) : ICommand<DropshipmentDto>, ITransactionalRequest;
