// <copyright file="GetSignatureAuditQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Reads the audit trail of an envelope with the result of the check of its hash chain.</summary>
/// <param name="Id">The envelope.</param>
public sealed record GetSignatureAuditQuery(Guid Id) : IRequest<SignatureAuditTrailDto>;
