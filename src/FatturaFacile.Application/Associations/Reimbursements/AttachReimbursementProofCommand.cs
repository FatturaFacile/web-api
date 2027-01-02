// <copyright file="AttachReimbursementProofCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>Attaches a receipt or another proof.</summary>
/// <param name="ReimbursementId">The reimbursement.</param>
/// <param name="FileName">The name of the file.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="Content">The file.</param>
public sealed record AttachReimbursementProofCommand(Guid ReimbursementId, string? FileName, string? ContentType, ReadOnlyMemory<byte>? Content)
    : IRequest<ReimbursementAttachmentDto>;
