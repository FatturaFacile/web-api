// <copyright file="SubmitRegistrationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Registers the company data of the signed-in supplier.</summary>
/// <param name="Bearer">The session token.</param>
/// <param name="Input">The data.</param>
/// <param name="Client">The client.</param>
public sealed record SubmitRegistrationCommand(string? Bearer, RegistrationInput Input, SupplierPortalClient Client) : IRequest<RegistrationReceiptDto>;
