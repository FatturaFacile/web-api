// <copyright file="AreaAccessContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Represents the authenticated member-area caller: contact, own member profile, minor wards, and taught courses.
/// </summary>
/// <param name="Token">The resolved portal access token.</param>
/// <param name="Contact">The contact linked to the token.</param>
/// <param name="Self">The caller's own adult member record, if any.</param>
/// <param name="Wards">Minor members in the caller's care.</param>
/// <param name="Courses">Courses the caller currently instructs.</param>
/// <param name="WardContacts">Contacts keyed by minor member identifier.</param>
public sealed record AreaAccessContext(
    PortalAccessToken Token,
    Contact Contact,
    AssociationMember? Self,
    IReadOnlyList<AssociationMember> Wards,
    IReadOnlyList<AssociationCourse> Courses,
    IReadOnlyDictionary<Guid, Contact> WardContacts)
{
    /// <summary>
    /// Returns all member subjects visible to this access context (self + wards).
    /// </summary>
    /// <returns>The visible member records.</returns>
    public IReadOnlyList<AssociationMember> Subjects() =>
        Self is null ? Wards : [Self, .. Wards];

    /// <summary>
    /// Resolves a member subject visible to this caller, throwing 404 otherwise.
    /// </summary>
    /// <param name="memberId">The member identifier.</param>
    /// <returns>The matching member.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the member is not in scope.</exception>
    public AssociationMember Subject(Guid memberId) =>
        Subjects().FirstOrDefault(m => m.Id == memberId)
        ?? throw AssociationErrors.NotFound("Member not found.");

    /// <summary>
    /// Determines whether the specified member is a minor ward in the caller's care.
    /// </summary>
    /// <param name="memberId">The member identifier.</param>
    /// <returns><see langword="true"/> when the caller is an active guardian of <paramref name="memberId"/>.</returns>
    public bool IsGuardianOf(Guid memberId) => Wards.Any(w => w.Id == memberId);

    /// <summary>
    /// Resolves a course taught by this caller, throwing 404 otherwise.
    /// </summary>
    /// <param name="courseId">The course identifier.</param>
    /// <returns>The matching course.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the course is not taught by the caller.</exception>
    public AssociationCourse Course(Guid courseId) =>
        Courses.FirstOrDefault(c => c.Id == courseId)
        ?? throw AssociationErrors.NotFound("Course not found.");

    /// <summary>
    /// Returns the roles held by the caller in the member area ("member", "guardian", "instructor").
    /// </summary>
    /// <returns>The list of role names.</returns>
    public IReadOnlyList<string> Roles()
    {
        List<string> roles = [];
        if (Self is not null)
        {
            roles.Add("member");
        }

        if (Wards.Count > 0)
        {
            roles.Add("guardian");
        }

        if (Courses.Count > 0)
        {
            roles.Add("instructor");
        }

        return roles;
    }
}
