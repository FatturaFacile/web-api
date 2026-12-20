// <copyright file="TestPagoPaConfigConnectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Asks the services whether they answer and accept the credentials of a PagoPA configuration.</summary>
/// <param name="Id">The configuration.</param>
public sealed record TestPagoPaConfigConnectionCommand(Guid Id) : ICommand<PagoPaConnectionDto>;
