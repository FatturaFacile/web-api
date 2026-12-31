// <copyright file="ListMemberCertificatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Lists the certificates of a person.</summary>
/// <param name="MemberId">The person.</param>
public sealed record ListMemberCertificatesQuery(Guid MemberId)
    : IRequest<IReadOnlyList<CertificateDto>>;
