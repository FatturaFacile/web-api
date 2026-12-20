// <copyright file="TestArubaConnectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Signs in to Aruba with the stored credentials to check them (owners and administrators).</summary>
public sealed record TestArubaConnectionCommand : ICommand<ArubaConnectionTestDto>, ITransactionalRequest;
