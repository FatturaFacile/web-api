// <copyright file="ListContractSignatureProvidersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Lists the names of the e-signature providers that can be used.
/// </summary>
public sealed record ListContractSignatureProvidersQuery : IQuery<IReadOnlyList<string>>;
