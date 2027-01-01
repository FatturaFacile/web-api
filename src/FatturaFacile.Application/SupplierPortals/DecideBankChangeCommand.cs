// <copyright file="DecideBankChangeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Takes a step on a bank detail change.</summary>
/// <param name="Id">The request.</param>
/// <param name="Action">verify-callback, approve, reject or cancel.</param>
/// <param name="Text">The note, comment or reason.</param>
public sealed record DecideBankChangeCommand(Guid Id, string Action, string? Text) : IRequest<SupplierBankChangeDto>;
