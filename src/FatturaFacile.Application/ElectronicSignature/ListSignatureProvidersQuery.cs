// <copyright file="ListSignatureProvidersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Lists the provider configurations of the company, the default first.</summary>
public sealed record ListSignatureProvidersQuery : IRequest<IReadOnlyList<SignatureProviderConfigDto>>;
