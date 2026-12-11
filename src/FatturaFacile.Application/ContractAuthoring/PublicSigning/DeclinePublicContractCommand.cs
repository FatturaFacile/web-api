// <copyright file="DeclinePublicContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.PublicSigning;

/// <summary>
/// The holder of a signing link refuses to sign, with a reason; the request ends declined. Not transactional, like the signature
/// action behind it.
/// </summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Reason">Why the holder declines.</param>
public sealed record DeclinePublicContractCommand(string? Token, string? Reason) : ICommand<PublicContractSigningDto>;
