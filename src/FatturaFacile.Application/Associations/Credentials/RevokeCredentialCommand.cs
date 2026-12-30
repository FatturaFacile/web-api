// <copyright file="RevokeCredentialCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Credentials;

/// <summary>Revokes a QR code or badge.</summary>
/// <param name="Id">The credential.</param>
public sealed record RevokeCredentialCommand(Guid Id) : IRequest;
