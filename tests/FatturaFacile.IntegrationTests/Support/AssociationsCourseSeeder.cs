// <copyright file="AssociationsCourseSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds a course and an event on top of the association seed.</summary>
public static class AssociationsCourseSeeder
{
    /// <summary>Seeds the courses of a new association.</summary>
    /// <param name="factory">The API factory.</param>
    /// <returns>The identifiers.</returns>
    public static Task<AssociationsCourseSeed> SeedCoursesAsync(this AssociationsFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedCoreAsync(factory);
    }

    private static async Task<AssociationsCourseSeed> SeedCoreAsync(AssociationsFactory factory)
    {
        var seed = await factory.SeedAssociationAsync();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var tenant = seed.World.Tenant;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        T Add<T>(T entity)
            where T : class, FatturaFacile.Domain.Primitives.ITenantEntity
        {
            entity.AssignTenant(tenant);
            _ = db.Add(entity);
            return entity;
        }

        var plan = await db.Set<AssociationFeePlan>().IgnoreQueryFilters().SingleAsync(p => p.TenantId == tenant);
        var resource = Add(new AssociationResource { Name = "Gym" });
        var course = Add(new AssociationCourse { Title = "Judo", ResourceId = resource.Id, FeePlanId = plan.Id, StartsOn = today.AddDays(-10), EndsOn = today.AddDays(60), Capacity = 1 });
        var schedule = Add(new AssociationCourseSchedule { CourseId = course.Id, Pattern = AssociationCourseSchedule.DailyPattern, StartsAt = new TimeOnly(18, 0), EndsAt = new TimeOnly(19, 0) });
        var suspension = Add(new AssociationCourseSuspension { CourseId = course.Id, StartsOn = today.AddDays(-3), EndsOn = today.AddDays(-3), Reason = "Holiday" });
        var instructor = Add(new AssociationCourseInstructor { CourseId = course.Id, MemberId = seed.AdultId });

        var party = Add(new AssociationCourse { Title = "Gala", Kind = "event", StartsOn = today });
        var ticket = Add(new AssociationTicketType { CourseId = party.Id, Name = "Entry", Price = 10m });
        _ = Add(new AssociationEventRegistration { CourseId = party.Id, TicketTypeId = ticket.Id, MemberId = seed.AdultId, TicketCode = $"OK{party.Id.ToString("N")[^18..]}" });
        _ = Add(new AssociationEventRegistration { CourseId = party.Id, TicketTypeId = ticket.Id, MemberId = seed.MinorId, Status = "waitlisted", TicketCode = $"WAIT{party.Id.ToString("N")[^16..]}" });
        _ = await db.SaveChangesAsync();

        return new AssociationsCourseSeed(seed, course.Id, plan.Id, instructor.Id, schedule.Id, suspension.Id, party.Id);
    }
}
