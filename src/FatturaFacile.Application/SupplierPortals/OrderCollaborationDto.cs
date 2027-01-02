// <copyright file="OrderCollaborationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>What the supplier can do on an order.</summary>
/// <param name="ConfirmationState">not_confirmed, confirmed or change_pending.</param>
/// <param name="OpenProposalId">The open proposal.</param>
/// <param name="LatestProposal">The newest proposal.</param>
/// <param name="CanConfirm">Whether the order can be confirmed.</param>
/// <param name="CanProposeChange">Whether a change can be proposed.</param>
/// <param name="CanCreateAsn">Whether a shipping notice can be created.</param>
/// <param name="AttachmentsCount">The shared files.</param>
public sealed record OrderCollaborationDto(string ConfirmationState, Guid? OpenProposalId, LatestProposalDto? LatestProposal, bool CanConfirm, bool CanProposeChange, bool CanCreateAsn, int AttachmentsCount);
