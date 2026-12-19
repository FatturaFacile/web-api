// <copyright file="ListSignatureEnvelopesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Lists the signature envelopes of the company, latest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Only this status.</param>
/// <param name="Level">Only this tier.</param>
/// <param name="Jurisdiction">Only this legal framework.</param>
/// <param name="Provider">Only this engine.</param>
/// <param name="SignableType">Only this kind of document.</param>
/// <param name="SignableId">Only this business document.</param>
/// <param name="Search">Text in the title, the verification code or the name or e-mail of a recipient.</param>
public sealed record ListSignatureEnvelopesQuery(
    GridRequest Grid,
    string? Status,
    string? Level,
    string? Jurisdiction,
    string? Provider,
    string? SignableType,
    Guid? SignableId,
    string? Search) : IRequest<GridResult<SignatureEnvelopeDto>>;
