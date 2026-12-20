// <copyright file="TestEbillBillerConnectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Asks the network whether it answers and accepts the credentials of a biller profile.</summary>
/// <param name="Id">The biller profile.</param>
public sealed record TestEbillBillerConnectionCommand(Guid Id) : ICommand<EbillBillerConnectionDto>;
