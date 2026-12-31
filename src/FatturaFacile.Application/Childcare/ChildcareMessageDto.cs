// <copyright file="ChildcareMessageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A message between the kindergarten and a family.</summary>
/// <param name="Id">The message.</param>
/// <param name="ChildId">The child.</param>
/// <param name="Direction">to_family or from_family.</param>
/// <param name="Body">The text.</param>
/// <param name="SenderUserId">The staff member who wrote it.</param>
/// <param name="SenderContactId">The family contact who wrote it.</param>
/// <param name="ReadAt">When it was read.</param>
/// <param name="CreatedAt">When it was sent.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareMessageDto(Guid Id, Guid ChildId, string Direction, string Body, Guid? SenderUserId, Guid? SenderContactId, DateTime? ReadAt, DateTime? CreatedAt, DateTime? UpdatedAt);
