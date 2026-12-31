// <copyright file="ListStaffMemberDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Lists the documents of a person.</summary>
/// <param name="MemberId">The person.</param>
public sealed record ListStaffMemberDocumentsQuery(Guid MemberId)
    : IRequest<IReadOnlyList<MemberDocumentDto>>;
