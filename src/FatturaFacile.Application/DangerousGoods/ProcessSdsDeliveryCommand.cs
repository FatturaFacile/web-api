// <copyright file="ProcessSdsDeliveryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Sends the mail of one queued ledger row.</summary>
/// <param name="Id">The ledger row.</param>
public sealed record ProcessSdsDeliveryCommand(Guid Id) : ICommand<bool>;
