// <copyright file="StoreCertificateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Stores a certificate and its scan.</summary>
/// <param name="MemberId">The person.</param>
/// <param name="Fields">The values.</param>
/// <param name="FileName">The scan name.</param>
/// <param name="ContentType">The scan MIME type.</param>
/// <param name="Content">The scan.</param>
public sealed record StoreCertificateCommand(Guid MemberId, CertificateFields Fields, string? FileName, string? ContentType, ReadOnlyMemory<byte>? Content)
    : IRequest<CertificateDto>;
