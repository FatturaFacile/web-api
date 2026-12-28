// <copyright file="AssociationsGovernanceSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds meetings, ballots, resources and book records on top of the association seed.</summary>
public static class AssociationsGovernanceSeeder
{
    /// <summary>Seeds the governance records of a new association.</summary>
    /// <param name="factory">The API factory.</param>
    /// <returns>The identifiers.</returns>
    public static Task<AssociationsGovernanceSeed> SeedGovernanceAsync(this AssociationsFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedCoreAsync(factory);
    }

    /// <summary>Reads the agenda of a meeting.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="meetingId">The meeting.</param>
    /// <returns>The points.</returns>
    public static Task<IReadOnlyList<AssociationMeetingAgendaItem>> AgendaItemsAsync(this AssociationsFactory factory, Guid meetingId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AgendaCoreAsync(factory, meetingId);
    }

    /// <summary>Opens the session of a meeting.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="meetingId">The meeting.</param>
    /// <returns>A task.</returns>
    public static Task HoldMeetingAsync(this AssociationsFactory factory, Guid meetingId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return HoldCoreAsync(factory, meetingId);
    }

    private static async Task<AssociationsGovernanceSeed> SeedCoreAsync(AssociationsFactory factory)
    {
        var seed = await factory.SeedAssociationAsync();
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var protector = scope.ServiceProvider.GetRequiredService<ISecretProtector>();
        var tenant = seed.World.Tenant;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        T Add<T>(T entity)
            where T : class, FatturaFacile.Domain.Primitives.ITenantEntity
        {
            entity.AssignTenant(tenant);
            _ = db.Add(entity);
            return entity;
        }

        var held = Add(new AssociationMeeting { Body = "assembly", Title = "Annual assembly", Status = "held", ScheduledAt = DateTime.UtcNow, HeldOnCall = "first" });
        var draft = Add(new AssociationMeeting { Body = "board", Title = "Board of spring", ScheduledAt = DateTime.UtcNow.AddDays(30) });
        var participant = Add(new AssociationMeetingParticipant { MeetingId = held.Id, MemberId = seed.AdultId });
        var open = Add(new AssociationBallot { MeetingId = held.Id, Question = "Approve the budget?" });
        var secret = Add(new AssociationBallot { MeetingId = held.Id, Question = "Elect?", IsSecret = true, Status = AssociationBallot.OpenStatus });
        var early = Add(new AssociationBallot { MeetingId = draft.Id, Question = "Later?" });
        var item = Add(new AssociationMeetingAgendaItem { MeetingId = draft.Id, Position = 1, Title = "Any other business" });
        var resource = Add(new AssociationResource { Name = "Court 1" });
        var closed = Add(new AssociationResource { Name = "Old hall", IsActive = false });
        _ = Add(new AssociationMinutes { MeetingId = held.Id, Title = "Minutes of the assembly", BodyProtected = protector.Protect("text") });
        _ = Add(new AssociationProtocolEntry
        {
            FiscalYear = today.Year,
            SequentialNumber = 1,
            Number = "P-1",
            RegisteredOn = today,
            Subject = "Request of the municipality",
            CorrespondentProtected = protector.Protect("=Town hall"),
        });
        _ = Add(new AssociationVolunteer { MemberId = seed.AdultId, Activity = "Coach", StartedOn = new DateOnly(today.Year, 1, 1) });
        _ = Add(new AssociationReimbursement { MemberId = seed.AdultId, Description = "Travel", IncurredOn = today, Amount = 12.5m, Status = "paid", PaidOn = today });
        var yearId = (await db.AssociationYears.IgnoreQueryFilters().FirstAsync(y => y.TenantId == tenant)).Id;
        var typeId = (await db.Set<AssociationMembershipType>().IgnoreQueryFilters().FirstAsync(t => t.TenantId == tenant)).Id;
        _ = Add(new AssociationMembership
        {
            MemberId = seed.AdultId,
            YearId = yearId,
            MembershipTypeId = typeId,
            CardNumber = "000001",
            ValidFrom = new DateOnly(today.Year, 1, 1),
            ValidTo = new DateOnly(today.Year, 12, 31),
        });
        _ = Add(new AssociationAccessLog { AreaId = seed.AreaId, DeviceId = Guid.NewGuid(), MemberId = seed.AdultId, Decision = "allow", ReasonCode = "ok", OccurredAt = DateTime.UtcNow });
        _ = await db.SaveChangesAsync();

        return new AssociationsGovernanceSeed(seed, held.Id, draft.Id, participant.Id, open.Id, secret.Id, early.Id, item.Id, resource.Id, closed.Id);
    }

    private static async Task<IReadOnlyList<AssociationMeetingAgendaItem>> AgendaCoreAsync(AssociationsFactory factory, Guid meetingId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await db.AssociationMeetingAgendaItems.IgnoreQueryFilters().Where(i => i.MeetingId == meetingId && i.DeletedAt == null).ToListAsync();
    }

    private static async Task HoldCoreAsync(AssociationsFactory factory, Guid meetingId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        _ = await db.Set<AssociationMeeting>().IgnoreQueryFilters().Where(m => m.Id == meetingId)
            .ExecuteUpdateAsync(set => set.SetProperty(m => m.Status, "held"));
    }
}
