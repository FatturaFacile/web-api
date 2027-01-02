// <copyright file="SendSupplierTwoFactorCodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Mails the code that turns the email second factor off.</summary>
/// <param name="Bearer">The supplier session token.</param>
public sealed record SendSupplierTwoFactorCodeCommand(string? Bearer) : IRequest<bool>;
