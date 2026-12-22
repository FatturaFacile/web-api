// <copyright file="ListInstructorCoursesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Handles <see cref="ListInstructorCoursesQuery"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
public sealed class ListInstructorCoursesQueryHandler(AssociationAreaTokenService areaTokens)
    : IRequestHandler<ListInstructorCoursesQuery, IReadOnlyList<InstructorCourseDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<InstructorCourseDto>> Handle(ListInstructorCoursesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<InstructorCourseDto>> HandleCoreAsync(ListInstructorCoursesQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        return access.Courses
            .Select(c => new InstructorCourseDto(
                c.Id,
                c.Title,
                c.Kind,
                c.StartsOn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                c.EndsOn?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)))
            .ToList();
    }
}
