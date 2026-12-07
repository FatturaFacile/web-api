// <copyright file="ConfirmBezugsteuerEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Confirms a reverse-charge entry, so that it counts in the return ("POST /api/v1/swiss-vat/bezugsteuer/{id}/confirm").
/// </summary>
/// <param name="Id">The entry.</param>
public sealed record ConfirmBezugsteuerEntryCommand(Guid Id) : ICommand<SwissVatBezugsteuerDto>, ITransactionalRequest;
