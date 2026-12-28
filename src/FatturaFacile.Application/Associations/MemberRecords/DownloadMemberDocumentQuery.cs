// <copyright file="DownloadMemberDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>Downloads a document shared with a member.</summary>
/// <param name="AreaToken">The X-Area-Token header.</param>
/// <param name="MemberId">The member.</param>
/// <param name="DocumentId">The document.</param>
public sealed record DownloadMemberDocumentQuery(string? AreaToken, Guid MemberId, Guid DocumentId) : IRequest<AssociationFileDto>;
