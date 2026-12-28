// <copyright file="AddTicketTypeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="AddTicketTypeCommand"/>.</summary>
/// <param name="courses">The courses.</param>
/// <param name="ticketTypes">The ticket types.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddTicketTypeCommandHandler(
    IRepository<AssociationCourse> courses,
    IRepository<AssociationTicketType> ticketTypes,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddTicketTypeCommand, TicketTypeDto>
{
    /// <inheritdoc/>
    public Task<TicketTypeDto> Handle(AddTicketTypeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TicketTypeDto> HandleCoreAsync(AddTicketTypeCommand request, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(request.CourseId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        var row = new AssociationTicketType { CourseId = course.Id, Name = request.Name!, Price = request.Price ?? 0m, Quantity = request.Quantity };
        await ticketTypes.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new TicketTypeDto(row.Id, row.Name, row.Price, row.Quantity, row.IsActive);
    }
}
