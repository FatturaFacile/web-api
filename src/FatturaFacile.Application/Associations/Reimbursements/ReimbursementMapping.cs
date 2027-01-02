// <copyright file="ReimbursementMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>Maps reimbursements to what the screens read.</summary>
public static class ReimbursementMapping
{
    /// <summary>Maps a reimbursement.</summary>
    /// <param name="row">The reimbursement.</param>
    /// <param name="protector">The protector of personal data.</param>
    /// <returns>The data transfer object, without proofs nor person.</returns>
    public static ReimbursementDto ToDto(AssociationReimbursement row, ISecretProtector protector)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new ReimbursementDto
        {
            Id = row.Id,
            MemberId = row.MemberId,
            VolunteerId = row.VolunteerId,
            Kind = row.Kind,
            IncurredOn = row.IncurredOn,
            Description = row.Description,
            Vehicle = row.Vehicle,
            Plate = protector.Reveal(row.PlateProtected),
            DistanceKm = row.DistanceKm,
            UnitPrice = row.UnitPrice,
            Amount = row.Amount,
            ProjectId = row.ProjectId,
            CampaignId = row.CampaignId,
            CostCenterId = row.CostCenterId,
            ExpenseAccountId = row.ExpenseAccountId,
            Status = row.Status,
            DecidedBy = row.DecidedBy,
            DecidedAt = row.DecidedAt is { } at ? DateTime.SpecifyKind(at, DateTimeKind.Utc) : null,
            RejectionReason = row.RejectionReason,
            PaidOn = row.PaidOn,
            PaymentMethod = row.PaymentMethod,
            JournalEntryId = row.JournalEntryId,
        };
    }

    /// <summary>Maps a proof.</summary>
    /// <param name="row">The proof.</param>
    /// <returns>The data transfer object.</returns>
    public static ReimbursementAttachmentDto ToDto(AssociationReimbursementAttachment row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new ReimbursementAttachmentDto(row.Id, row.ReimbursementId, row.OriginalName, row.MimeType, row.Size);
    }
}
