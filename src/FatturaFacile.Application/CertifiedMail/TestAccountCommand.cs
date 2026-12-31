// <copyright file="TestAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Tests the connection and the login of a mailbox.
/// </summary>
/// <param name="Id">The mailbox.</param>
public sealed record TestAccountCommand(
    Guid Id) : ICommand<ConnectionTestResult>;
