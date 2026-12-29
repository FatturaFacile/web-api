// <copyright file="ChildcareReferencePersonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A reference person, decrypted.</summary>
/// <param name="Id">The person.</param>
/// <param name="ChildId">The child.</param>
/// <param name="FullName">The name.</param>
/// <param name="Phone">The phone.</param>
/// <param name="Email">The email.</param>
/// <param name="Relationship">The relationship.</param>
/// <param name="IsGuardian">Whether a guardian.</param>
/// <param name="CanPickUp">Whether allowed to pick up.</param>
/// <param name="PortalContactId">The portal contact.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareReferencePersonDto(Guid Id, Guid ChildId, string FullName, string? Phone, string? Email, string Relationship, bool IsGuardian, bool CanPickUp, Guid? PortalContactId, DateTime? CreatedAt, DateTime? UpdatedAt);
