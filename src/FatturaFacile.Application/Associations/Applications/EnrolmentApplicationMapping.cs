// <copyright file="EnrolmentApplicationMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Applications;

/// <summary>Maps enrolment applications.</summary>
public static class EnrolmentApplicationMapping
{
    /// <summary>Maps an application without its submitted data.</summary>
    /// <param name="application">The application.</param>
    /// <returns>The view.</returns>
    public static EnrolmentApplicationDto ToDto(AssociationEnrolmentApplication application)
    {
        ArgumentNullException.ThrowIfNull(application);
        return new EnrolmentApplicationDto(
            application.Id,
            application.FormId,
            application.MemberId,
            application.MembershipId,
            application.Status,
            application.DecisionReference,
            application.DecidedBy,
            application.DecidedAt,
            application.DecisionNotes,
            application.CreatedAt);
    }
}
