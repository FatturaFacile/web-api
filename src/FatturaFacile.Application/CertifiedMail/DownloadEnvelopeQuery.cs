// <copyright file="DownloadEnvelopeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Downloads a file of the envelope of a message.</summary>
/// <param name="Id">The message.</param>
/// <param name="Kind">eml, postacert, daticert or signature.</param>
public sealed record DownloadEnvelopeQuery(Guid Id, string Kind) : IRequest<CertifiedMailFile>;
