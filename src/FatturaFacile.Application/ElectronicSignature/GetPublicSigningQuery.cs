// <copyright file="GetPublicSigningQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Opens the signing page of a recipient; the first visit is written to the audit trail.</summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Ip">The network address of the visitor.</param>
/// <param name="UserAgent">The browser of the visitor.</param>
public sealed record GetPublicSigningQuery(string? Token, string? Ip, string? UserAgent) : IRequest<PublicSigningDto>;
