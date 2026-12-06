// <copyright file="RevokeTrustedDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Revokes one trusted device of the signed-in user.
/// </summary>
/// <param name="Id">The device identifier.</param>
public sealed record RevokeTrustedDeviceCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
