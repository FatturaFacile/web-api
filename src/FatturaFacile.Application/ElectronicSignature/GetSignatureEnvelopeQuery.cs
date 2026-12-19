// <copyright file="GetSignatureEnvelopeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Shows a signature envelope with its recipients.</summary>
/// <param name="Id">The envelope.</param>
public sealed record GetSignatureEnvelopeQuery(Guid Id) : IRequest<SignatureEnvelopeDto>;
