// <copyright file="GetSignaturePolicyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Reads the policy that applies to a kind of document and an amount.</summary>
/// <param name="DocumentType">The kind of document.</param>
/// <param name="Amount">The amount of the document, if it has one.</param>
public sealed record GetSignaturePolicyQuery(string? DocumentType, decimal? Amount) : IRequest<SignaturePolicyDto>;
