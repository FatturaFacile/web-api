// <copyright file="BootstrapSupportUserCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SupportBootstrap;

/// <summary>
/// Creates the support account when it does not exist and mails it the credentials (Laravel "BootstrapSupportUserController"). The
/// caller proves it knows the configured secret.
/// </summary>
/// <param name="ProvidedSecret">The value of the "X-Bootstrap-Secret" header.</param>
public sealed record BootstrapSupportUserCommand(string? ProvidedSecret) : ICommand<SupportBootstrapResult>, ITransactionalRequest;
