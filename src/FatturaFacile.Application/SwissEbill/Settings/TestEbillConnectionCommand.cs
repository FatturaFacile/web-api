// <copyright file="TestEbillConnectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Verifies the connection of an issuer and records the outcome. The command is not transactional: no database
/// transaction stays open while the gateway is called.
/// </summary>
/// <param name="IssuerId">The issuer, or <see langword="null"/> for the default one.</param>
public sealed record TestEbillConnectionCommand(Guid? IssuerId = null) : ICommand<EbillConnectionTestDto>;
