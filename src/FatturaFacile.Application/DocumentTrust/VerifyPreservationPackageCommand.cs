// <copyright file="VerifyPreservationPackageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Checks the integrity of a closed package and keeps the result.</summary>
/// <param name="Id">The package.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record VerifyPreservationPackageCommand(Guid Id, string? IpAddress) : ICommand<PreservationVerificationDto>, ITransactionalRequest;
