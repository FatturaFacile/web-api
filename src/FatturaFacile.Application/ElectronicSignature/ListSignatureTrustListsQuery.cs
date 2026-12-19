// <copyright file="ListSignatureTrustListsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Reads the state of the trusted lists the validator relies on.</summary>
public sealed record ListSignatureTrustListsQuery : IRequest<SignatureTrustListsDto>;
