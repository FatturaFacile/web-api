// <copyright file="ShiftPlanningTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ShiftPlanning;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.ShiftPlanning;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the shift planning HTTP tests.</summary>
public static class ShiftPlanningTestSupport
{
    /// <summary>The route of the planner.</summary>
    public const string Roster = "/api/v1/shift-planning";

    /// <summary>The route of the self-service.</summary>
    public const string My = "/api/v1/shift-planning/my";

    /// <summary>The Monday of the draft roster week (winter time in Zurich).</summary>
    public static readonly DateOnly DraftMonday = new(2098, 3, 3);

    /// <summary>The Monday of the published roster week.</summary>
    public static readonly DateOnly PublishedMonday = new(2098, 3, 10);

    /// <summary>The Monday of the locked roster week.</summary>
    public static readonly DateOnly LockedMonday = new(2098, 3, 17);

    /// <summary>The Monday of the published roster week that is over.</summary>
    public static readonly DateOnly PastMonday = new(2020, 1, 6);

    /// <summary>Seeds the staff, the templates and the roster periods of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="world">The company.</param>
    /// <returns>The identifiers.</returns>
    public static Task<RosterSeed> SeedRosterAsync(this ApiFactory factory, PurchasesWorld world)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return SeedRosterCoreAsync(factory, world);
    }

    /// <summary>Adds a stored shift directly to the database.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="seed">The seeded company.</param>
    /// <param name="period">The roster period.</param>
    /// <param name="template">The template.</param>
    /// <param name="day">The local day.</param>
    /// <param name="employee">The employee, or null for an open shift.</param>
    /// <param name="skill">The required skill.</param>
    /// <returns>The identifier of the shift.</returns>
    public static Task<Guid> AddShiftAsync(this ApiFactory factory, RosterSeed seed, Guid period, Guid template, DateOnly day, Guid? employee, Guid? skill = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(seed);
        return factory.InGlobalScopeAsync(async db =>
        {
            var kind = await db.Set<RosterShiftTemplate>().IgnoreQueryFilters().FirstAsync(x => x.Id == template);
            var roster = await db.Set<RosterSchedulePeriod>().IgnoreQueryFilters().FirstAsync(x => x.Id == period);
            var (start, end) = RosterTemplateTimes.InstantsOn(roster.Jurisdiction, kind, day);
            var shift = new RosterShiftAssignment
            {
                RosterSchedulePeriodId = period,
                EmployeeId = employee,
                ShiftDate = day,
                ShiftTemplateId = template,
                StartAt = start,
                EndAt = end,
                RequiredRoleOrSkillId = skill,
                EstimatedLaborCost = 150m,
                SurchargeBreakdownJson = RosterJson.WriteSurcharges(new RosterSurcharges { WorkedMinutes = 450, NightMinutes = 60 }),
                ComplianceWarningsJson = RosterJson.WriteIssues([RosterIssue.Warning("CH.SUNDAY_WORK_PERMIT")]),
            };
            shift.AssignTenant(seed.Tenant);
            db.Add(shift);
            await db.SaveChangesAsync();
            return shift.Id;
        });
    }

    /// <summary>Changes the status of a roster period directly in the database.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="period">The period.</param>
    /// <param name="status">The new status.</param>
    /// <returns>A task.</returns>
    public static Task SetPeriodStatusAsync(this ApiFactory factory, Guid period, string status)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var roster = await db.Set<RosterSchedulePeriod>().IgnoreQueryFilters().FirstAsync(x => x.Id == period);
            roster.Status = status;
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Adds leave of an employee in the human resources table.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="seed">The seeded company.</param>
    /// <param name="employee">The employee.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="status">The status of the request.</param>
    /// <returns>A task.</returns>
    public static Task AddLeaveAsync(this ApiFactory factory, RosterSeed seed, Guid employee, DateOnly from, DateOnly to, string status)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(seed);
        return factory.InGlobalScopeAsync(async db =>
        {
            var kind = new LeaveType { Code = "V" + Guid.NewGuid().ToString("N")[..6], Name = "Vacation", Category = "vacation", IsPaid = true };
            kind.AssignTenant(seed.Tenant);
            db.Add(kind);
            await db.SaveChangesAsync();
            var request = new LeaveRequest { EmployeeId = employee, LeaveTypeId = kind.Id, RequestNumber = "LR-" + Guid.NewGuid().ToString("N")[..8], StartDate = from, EndDate = to, Status = status };
            request.AssignTenant(seed.Tenant);
            db.Add(request);
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Adds a leave request of leave management for an employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="seed">The seeded company.</param>
    /// <param name="employee">The employee.</param>
    /// <param name="day">The day.</param>
    /// <param name="status">The status of the request.</param>
    /// <returns>A task.</returns>
    public static Task AddManagedLeaveAsync(this ApiFactory factory, RosterSeed seed, Guid employee, DateOnly day, string status)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(seed);
        return factory.InGlobalScopeAsync(async db =>
        {
            var request = new LmLeaveRequest { EmployeeId = employee, RequestNumber = "LM-" + Guid.NewGuid().ToString("N")[..8], LeaveType = "vacation", StartDate = day, EndDate = day, Status = status };
            request.AssignTenant(seed.Tenant);
            db.Add(request);
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Adds a mandatory certificate of an employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="seed">The seeded company.</param>
    /// <param name="employee">The employee.</param>
    /// <param name="status">The status of the certificate.</param>
    /// <param name="expiry">The expiry date, if any.</param>
    /// <returns>A task.</returns>
    public static Task AddCertificateAsync(this ApiFactory factory, RosterSeed seed, Guid employee, string status, DateOnly? expiry)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(seed);
        return factory.InGlobalScopeAsync(async db =>
        {
            var certificate = new Certification { EmployeeId = employee, Code = "FIRE", Name = "Fire safety", IsMandatory = true, Status = status, ExpiryDate = expiry };
            certificate.AssignTenant(seed.Tenant);
            db.Add(certificate);
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Deletes a stored shift (soft delete).</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="shift">The shift.</param>
    /// <returns>A task.</returns>
    public static Task DeleteShiftAsync(this ApiFactory factory, Guid shift)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<RosterShiftAssignment>().IgnoreQueryFilters().FirstAsync(x => x.Id == shift);
            row.MarkDeleted(DateTime.UtcNow, by: null);
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Reads a stored shift.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="shift">The shift.</param>
    /// <returns>The stored row.</returns>
    public static Task<RosterShiftAssignment> ReadShiftAsync(this ApiFactory factory, Guid shift)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<RosterShiftAssignment>().IgnoreQueryFilters().AsNoTracking().FirstAsync(x => x.Id == shift));
    }

    /// <summary>Reads a stored swap request.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="swap">The swap request.</param>
    /// <returns>The stored row.</returns>
    public static Task<RosterShiftSwapRequest> ReadSwapAsync(this ApiFactory factory, Guid swap)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<RosterShiftSwapRequest>().IgnoreQueryFilters().AsNoTracking().FirstAsync(x => x.Id == swap));
    }

    /// <summary>Reads a stored roster period.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="period">The period.</param>
    /// <returns>The stored row.</returns>
    public static Task<RosterSchedulePeriod> ReadPeriodAsync(this ApiFactory factory, Guid period)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<RosterSchedulePeriod>().IgnoreQueryFilters().AsNoTracking().FirstAsync(x => x.Id == period));
    }

    /// <summary>Counts the stored shifts of a roster period.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="period">The period.</param>
    /// <returns>The number of shifts.</returns>
    public static Task<int> CountShiftsAsync(this ApiFactory factory, Guid period)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<RosterShiftAssignment>().IgnoreQueryFilters().CountAsync(x => x.RosterSchedulePeriodId == period));
    }

    /// <summary>Adds a published Swiss week starting on a day close to today, for what only looks at the weeks ahead.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="seed">The seeded roster.</param>
    /// <param name="start">The first day of the week.</param>
    /// <returns>The identifier of the period.</returns>
    public static Task<Guid> AddPublishedWeekAsync(this ApiFactory factory, RosterSeed seed, DateOnly start)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(seed);
        return factory.InGlobalScopeAsync(async db =>
        {
            var period = Period(seed.Tenant, start, RosterStatuses.Published, RosterJurisdictions.Switzerland);
            db.Add(period);
            await db.SaveChangesAsync();
            return period.Id;
        });
    }

    private static Employee Person(Guid tenant, string number, string first, string last, Guid? user, Guid? position)
    {
        var person = new Employee
        {
            EmployeeNumber = number,
            FirstName = first,
            LastName = last,
            FullName = first + " " + last,
            WorkEmail = first.ToLowerInvariant() + "." + number.ToLowerInvariant() + "@example.test",
            UserId = user,
            PositionId = position,
            HireDate = new DateOnly(2019, 1, 1),
        };
        person.AssignTenant(tenant);
        return person;
    }

    private static RosterShiftTemplate Template(Guid tenant, string code, int startHour, int endHour)
    {
        var template = new RosterShiftTemplate
        {
            Code = code,
            NameJson = "{\"en\":\"" + code + "\",\"it\":\"" + code + " it\"}",
            StartTime = new TimeOnly(startHour, 0),
            EndTime = new TimeOnly(endHour, 0),
            BreakMinutes = 30,
            ColorHex = "#1890FF",
        };
        template.AssignTenant(tenant);
        return template;
    }

    private static RosterSchedulePeriod Period(Guid tenant, DateOnly monday, string status, string jurisdiction)
    {
        var period = new RosterSchedulePeriod
        {
            PeriodType = RosterPeriodTypes.Weekly,
            Jurisdiction = jurisdiction,
            StartDate = monday,
            EndDate = monday.AddDays(6),
            Status = status,
        };
        period.AssignTenant(tenant);
        return period;
    }

    private static async Task<RosterSeed> SeedRosterCoreAsync(ApiFactory factory, PurchasesWorld world)
    {
        var memberUser = await factory.TravelUserIdAsync(world.MemberEmail);
        return await factory.InGlobalScopeAsync(async db =>
        {
            var tenant = world.Tenant;
            var position = new Position { Code = "COOK", Title = "Cook" };
            position.AssignTenant(tenant);
            db.Add(position);
            await db.SaveChangesAsync();
            var ada = Person(tenant, "RS-1", "Ada", "Rossi", world.Owner, null);
            var bob = Person(tenant, "RS-2", "Bob", "Verdi", memberUser, position.Id);
            var cleo = Person(tenant, "RS-3", "Cleo", "Bianchi", null, null);
            var dan = Person(tenant, "RS-4", "Dan", "Neri", null, null);
            db.AddRange(ada, bob, cleo, dan);
            await db.SaveChangesAsync();
            foreach (var person in new[] { ada, bob, cleo })
            {
                var contract = new EmploymentContract { EmployeeId = person.Id, ContractNumber = "C-" + person.EmployeeNumber, StartDate = new DateOnly(2020, 1, 1), WeeklyHours = 40m, HourlyRate = 20m, IsActive = true };
                contract.AssignTenant(tenant);
                db.Add(contract);
            }

            var early = Template(tenant, "EARLY", 6, 14);
            var late = Template(tenant, "LATE", 14, 22);
            var night = Template(tenant, "NIGHT", 22, 6);
            var old = Template(tenant, "OLD", 6, 14);
            old.IsActive = false;
            var draft = Period(tenant, DraftMonday, RosterStatuses.Draft, RosterJurisdictions.Switzerland);
            var published = Period(tenant, PublishedMonday, RosterStatuses.Published, RosterJurisdictions.Switzerland);
            var locked = Period(tenant, LockedMonday, RosterStatuses.Locked, RosterJurisdictions.Switzerland);
            var past = Period(tenant, PastMonday, RosterStatuses.Published, RosterJurisdictions.Switzerland);
            var italy = Period(tenant, DraftMonday, RosterStatuses.Draft, RosterJurisdictions.Italy);
            db.AddRange(early, late, night, old, draft, published, locked, past, italy);
            await db.SaveChangesAsync();
            return new RosterSeed(tenant, ada.Id, bob.Id, cleo.Id, dan.Id, position.Id, early.Id, late.Id, night.Id, old.Id, draft.Id, published.Id, locked.Id, past.Id, italy.Id);
        });
    }
}
