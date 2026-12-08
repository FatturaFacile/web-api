// <copyright file="PecEndpoint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Connection;

/// <summary>
/// A server of a certified mailbox with its login.
/// </summary>
/// <param name="Host">The host.</param>
/// <param name="Port">The port.</param>
/// <param name="Username">The user name.</param>
/// <param name="Password">The clear text password.</param>
public sealed record PecEndpoint(string Host, int Port, string Username, string Password);
