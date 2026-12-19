// <copyright file="GetSignatureLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Reads what the forms of the signature center need: the allowed values, the providers and the templates in use.</summary>
public sealed record GetSignatureLookupsQuery : IRequest<SignatureLookupsDto>;
