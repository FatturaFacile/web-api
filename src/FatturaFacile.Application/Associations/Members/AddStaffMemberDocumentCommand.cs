// <copyright file="AddStaffMemberDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Attaches a document to a person.</summary>
/// <param name="MemberId">The person.</param>
/// <param name="Fields">The values.</param>
/// <param name="FileName">The file name.</param>
/// <param name="ContentType">The MIME type.</param>
/// <param name="Content">The content.</param>
public sealed record AddStaffMemberDocumentCommand(Guid MemberId, MemberDocumentFields Fields, string? FileName, string? ContentType, ReadOnlyMemory<byte>? Content)
    : IRequest<MemberDocumentDto>;
