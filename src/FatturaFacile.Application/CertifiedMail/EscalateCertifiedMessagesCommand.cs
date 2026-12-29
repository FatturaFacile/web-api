// <copyright file="EscalateCertifiedMessagesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Reports the acts of the company nobody took charge of to its owners and administrators.</summary>
public sealed record EscalateCertifiedMessagesCommand : ICommand<int>;
