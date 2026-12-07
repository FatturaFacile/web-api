// <copyright file="ExcludeBezugsteuerEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Excludes a reverse-charge entry from the return ("POST /api/v1/swiss-vat/bezugsteuer/{id}/exclude").
/// </summary>
/// <param name="Id">The entry.</param>
public sealed record ExcludeBezugsteuerEntryCommand(Guid Id) : ICommand<SwissVatBezugsteuerDto>, ITransactionalRequest;
