// <copyright file="AssociationsMemberAreaAndAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests for the first 14 Associations endpoints (T2-7):
/// access verification, member-area profile, contact updates, cards/PDF, calendar,
/// authorizations, ballots/voting, instalment payment links, and instructor courses/attendance.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsMemberAreaAndAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string AccessVerifyUrl = "/api/v1/association-access/verify";
    private const string AreaRoot = "/api/v1/association-area";

    /// <summary>
    /// Verifies that missing or invalid device/area credentials return 401 Unauthorized.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UnauthenticatedRequests_ReturnUnauthorized()
    {
        using var client = factory.CreateHttpsClient();

        using var verifyRes = await client.PostAsJsonAsync(AccessVerifyUrl, new { credential = "AC1.abc.def" });
        Assert.Equal(HttpStatusCode.Unauthorized, verifyRes.StatusCode);

        using var meRes = await client.GetAsync($"{AreaRoot}/me");
        Assert.Equal(HttpStatusCode.Unauthorized, meRes.StatusCode);

        using var ballotsRes = await client.GetAsync($"{AreaRoot}/ballots");
        Assert.Equal(HttpStatusCode.Unauthorized, ballotsRes.StatusCode);
    }

    /// <summary>
    /// Verifies reader device authentication and real-time QR/badge entry and exit verification.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AccessVerify_EvaluatesQrAndBadgeEntryAndExit()
    {
        var seed = await SeedAssociationWorldAsync();
        using var client = factory.CreateHttpsClient();

        // 1. Valid QR entry -> allow / granted
        using var entryReq = new HttpRequestMessage(HttpMethod.Post, AccessVerifyUrl)
        {
            Content = JsonContent.Create(new { credential = seed.AdultQrPayload, direction = "in" }),
        };
        entryReq.Headers.Add("X-Device-Key", seed.DeviceKey);
        entryReq.Headers.Add("X-Device-Secret", seed.DeviceSecret);

        using var entryRes = await client.SendAsync(entryReq);
        Assert.Equal(HttpStatusCode.OK, entryRes.StatusCode);
        var entryData = await entryRes.DataAsync();
        Assert.Equal("allow", entryData.GetProperty("decision").GetString());
        Assert.Equal("granted", entryData.GetProperty("reason_code").GetString());
        Assert.Equal(1, entryData.GetProperty("occupancy").GetInt32());

        // 2. Exit -> allow / exit_recorded, occupancy drops to 0
        using var exitReq = new HttpRequestMessage(HttpMethod.Post, AccessVerifyUrl)
        {
            Content = JsonContent.Create(new { credential = seed.AdultQrPayload, direction = "out" }),
        };
        exitReq.Headers.Add("X-Device-Key", seed.DeviceKey);
        exitReq.Headers.Add("X-Device-Secret", seed.DeviceSecret);

        using var exitRes = await client.SendAsync(exitReq);
        Assert.Equal(HttpStatusCode.OK, exitRes.StatusCode);
        var exitData = await exitRes.DataAsync();
        Assert.Equal("allow", exitData.GetProperty("decision").GetString());
        Assert.Equal("exit_recorded", exitData.GetProperty("reason_code").GetString());
        Assert.Equal(0, exitData.GetProperty("occupancy").GetInt32());

        // 3. Unknown credential -> deny / unknown_credential
        using var unknownReq = new HttpRequestMessage(HttpMethod.Post, AccessVerifyUrl)
        {
            Content = JsonContent.Create(new { credential = "UNKNOWN-BADGE" }),
        };
        unknownReq.Headers.Add("X-Device-Key", seed.DeviceKey);
        unknownReq.Headers.Add("X-Device-Secret", seed.DeviceSecret);

        using var unknownRes = await client.SendAsync(unknownReq);
        Assert.Equal(HttpStatusCode.OK, unknownRes.StatusCode);
        var unknownData = await unknownRes.DataAsync();
        Assert.Equal("deny", unknownData.GetProperty("decision").GetString());
        Assert.Equal("unknown_credential", unknownData.GetProperty("reason_code").GetString());
    }

    /// <summary>
    /// Verifies member-area profile, contact update, ward contact update, authorizations,
    /// calendar, digital card, card PDF, instalment payment link, ballots, and instructor endpoints.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MemberArea_AllThirteenEndpoints_WorkEndToEnd()
    {
        var seed = await SeedAssociationWorldAsync();
        using var client = factory.CreateHttpsClient();

        // 1. GET /association-area/me
        var meData = await SendAreaGetAsync(client, $"{AreaRoot}/me", seed.AdultAreaToken);
        var roles = meData.GetProperty("roles").EnumerateArray().Select(e => e.GetString()).ToList();
        Assert.Contains("member", roles);
        Assert.Contains("guardian", roles);
        Assert.Contains("instructor", roles);
        Assert.Equal(seed.AdultMemberId.ToString(), meData.GetProperty("profile").GetProperty("id").GetString());
        Assert.Equal(1, meData.GetProperty("wards").GetArrayLength());

        // 2. PUT /association-area/me/contact
        var updatedMe = await SendAreaAsync(
            client,
            HttpMethod.Put,
            $"{AreaRoot}/me/contact",
            seed.AdultAreaToken,
            new
            {
                email = "updated.adult@example.com",
                phone = "+41791112233",
                address = new { street = "Via Nassa", house_number = "10", postal_code = "6900", city = "Lugano", state_canton = "TI" },
            },
            HttpStatusCode.OK);
        Assert.Equal("updated.adult@example.com", updatedMe.GetProperty("email").GetString());
        Assert.Equal("+41791112233", updatedMe.GetProperty("phone").GetString());

        // 3. PUT /association-area/members/{id}/contact (ward)
        var updatedWard = await SendAreaAsync(
            client,
            HttpMethod.Put,
            $"{AreaRoot}/members/{seed.MinorMemberId}/contact",
            seed.AdultAreaToken,
            new { email = "ward.updated@example.com", phone = "+41794445566" },
            HttpStatusCode.OK);
        Assert.Equal("ward.updated@example.com", updatedWard.GetProperty("email").GetString());

        // Cannot update adult own contact via /members/{id}/contact (not a ward) -> 404
        _ = await SendAreaAsync(
            client,
            HttpMethod.Put,
            $"{AreaRoot}/members/{seed.AdultMemberId}/contact",
            seed.AdultAreaToken,
            new { email = "nope@example.com" },
            HttpStatusCode.NotFound);

        // 4. GET /association-area/members/{id}/authorizations
        var auths = await SendAreaGetAsync(client, $"{AreaRoot}/members/{seed.MinorMemberId}/authorizations", seed.AdultAreaToken);
        Assert.Equal(1, auths.GetArrayLength());
        Assert.Equal("Trip Consent", auths[0].GetProperty("title").GetString());

        // 5. GET /association-area/members/{id}/calendar
        var fromStr = seed.LessonDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var calendarData = await SendAreaGetAsync(
            client,
            $"{AreaRoot}/members/{seed.AdultMemberId}/calendar?from={fromStr}&to={fromStr}",
            seed.AdultAreaToken);
        Assert.Equal(1, calendarData.GetArrayLength());
        Assert.Equal(seed.CourseId.ToString(), calendarData[0].GetProperty("course_id").GetString());

        // 6. GET /association-area/members/{id}/card
        var cardData = await SendAreaGetAsync(client, $"{AreaRoot}/members/{seed.AdultMemberId}/card", seed.AdultAreaToken);
        Assert.Equal("CARD-001", cardData.GetProperty("card_number").GetString());
        Assert.Equal(seed.AdultQrPayload, cardData.GetProperty("qr").GetString());

        // 7. GET /association-area/members/{id}/card/pdf
        using var pdfReq = new HttpRequestMessage(HttpMethod.Get, $"{AreaRoot}/members/{seed.AdultMemberId}/card/pdf");
        pdfReq.Headers.Add("X-Area-Token", seed.AdultAreaToken);
        using var pdfRes = await client.SendAsync(pdfReq);
        Assert.Equal(HttpStatusCode.OK, pdfRes.StatusCode);
        Assert.Equal("application/pdf", pdfRes.Content.Headers.ContentType?.MediaType);
        var pdfBytes = await pdfRes.Content.ReadAsByteArrayAsync();
        Assert.True(pdfBytes.Length > 100);

        // 8. POST /association-area/instalments/{id}/pay
        var payData = await SendAreaAsync(
            client,
            HttpMethod.Post,
            $"{AreaRoot}/instalments/{seed.OpenInstalmentId}/pay",
            seed.AdultAreaToken,
            payload: null,
            HttpStatusCode.Created);
        Assert.Equal(120m, payData.GetProperty("amount").GetDecimal());
        Assert.StartsWith("/local-payment/", payData.GetProperty("url").GetString(), StringComparison.Ordinal);

        // 9. GET /association-area/ballots & POST /association-area/ballots/{id}/vote
        var ballotsData = await SendAreaGetAsync(client, $"{AreaRoot}/ballots", seed.AdultAreaToken);
        Assert.Equal(1, ballotsData.GetArrayLength());
        Assert.True(ballotsData[0].GetProperty("can_vote_self").GetBoolean());

        var voteData = await SendAreaAsync(
            client,
            HttpMethod.Post,
            $"{AreaRoot}/ballots/{seed.BallotId}/vote",
            seed.AdultAreaToken,
            new { choice = "yes" },
            HttpStatusCode.Created);
        Assert.True(voteData.GetProperty("recorded").GetBoolean());

        // Duplicate vote -> 409 Conflict
        _ = await SendAreaAsync(
            client,
            HttpMethod.Post,
            $"{AreaRoot}/ballots/{seed.BallotId}/vote",
            seed.AdultAreaToken,
            new { choice = "no" },
            HttpStatusCode.Conflict);

        // 10. GET /association-area/instructor/courses
        var coursesData = await SendAreaGetAsync(client, $"{AreaRoot}/instructor/courses", seed.AdultAreaToken);
        Assert.Equal(1, coursesData.GetArrayLength());
        Assert.Equal(seed.CourseId.ToString(), coursesData[0].GetProperty("id").GetString());

        // 11. GET /association-area/instructor/courses/{id}/participants
        var participantsData = await SendAreaGetAsync(
            client,
            $"{AreaRoot}/instructor/courses/{seed.CourseId}/participants",
            seed.AdultAreaToken);
        Assert.Equal(1, participantsData.GetArrayLength());
        Assert.Equal(seed.AdultMemberId.ToString(), participantsData[0].GetProperty("member_id").GetString());

        // 12. POST /association-area/instructor/courses/{id}/attendance
        var attendanceData = await SendAreaAsync(
            client,
            HttpMethod.Post,
            $"{AreaRoot}/instructor/courses/{seed.CourseId}/attendance",
            seed.AdultAreaToken,
            new
            {
                date = fromStr,
                entries = new[] { new { member_id = seed.AdultMemberId, status = "present" } },
            },
            HttpStatusCode.OK);
        Assert.Equal(1, attendanceData.GetArrayLength());
        Assert.Equal("present", attendanceData[0].GetProperty("status").GetString());
    }

    private static async Task<JsonElement> SendAreaGetAsync(HttpClient client, string url, string areaToken)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Add("X-Area-Token", areaToken);
        using var res = await client.SendAsync(req);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        return await res.DataAsync();
    }

    private static async Task<JsonElement> SendAreaAsync(
        HttpClient client,
        HttpMethod method,
        string url,
        string areaToken,
        object? payload,
        HttpStatusCode expectedStatus)
    {
        using var req = new HttpRequestMessage(method, url);
        req.Headers.Add("X-Area-Token", areaToken);
        if (payload is not null)
        {
            req.Content = JsonContent.Create(payload);
        }

        using var res = await client.SendAsync(req);
        Assert.Equal(expectedStatus, res.StatusCode);
        var root = await res.ReadJsonAsync();
        return root.TryGetProperty("data", out var data) ? data : root;
    }

    private async Task<AssociationSeed> SeedAssociationWorldAsync()
    {
        var world = await factory.SeedInvoicingWorldAsync("AssociationsT27");
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<Infrastructure.Persistence.ApplicationDbContext>();
        var credService = scope.ServiceProvider.GetRequiredService<AssociationCredentialService>();
        var protector = scope.ServiceProvider.GetRequiredService<FatturaFacile.Application.Iam.Common.ISecretProtector>();

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var lessonDate = today.AddDays(-1);

        var adultContact = new Contact(ContactTypes.Customer, "CH");
        adultContact.AssignTenant(world.Tenant);
        adultContact.SetLegalProfile(null, null, "Giulia", "Bianchi");
        adultContact.SetChannels("giulia@example.com", "+41790001122");

        var minorContact = new Contact(ContactTypes.Customer, "CH");
        minorContact.AssignTenant(world.Tenant);
        minorContact.SetLegalProfile(null, null, "Luca", "Bianchi");
        minorContact.SetChannels("luca@example.com", null);
        await db.Contacts.AddRangeAsync(adultContact, minorContact);

        var adultMember = new AssociationMember
        {
            ContactId = adultContact.Id,
            Status = "active",
            BirthDateProtected = protector.Protect("1990-05-10"),
        };
        adultMember.AssignTenant(world.Tenant);

        var minorMember = new AssociationMember
        {
            ContactId = minorContact.Id,
            Status = "active",
            BirthDateProtected = protector.Protect(today.AddYears(-10).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
        };
        minorMember.AssignTenant(world.Tenant);
        await db.AssociationMembers.AddRangeAsync(adultMember, minorMember);

        var guardianship = new AssociationGuardianship
        {
            MinorMemberId = minorMember.Id,
            GuardianContactId = adultContact.Id,
            Relationship = "parent",
            IsPrimary = true,
        };
        guardianship.AssignTenant(world.Tenant);
        await db.AssociationGuardianships.AddAsync(guardianship);

        var authorization = new AssociationAuthorization
        {
            MinorMemberId = minorMember.Id,
            GuardianshipId = guardianship.Id,
            Title = "Trip Consent",
            Body = "Consent body",
            BodyHash = "abc",
            Status = "pending",
        };
        authorization.AssignTenant(world.Tenant);
        await db.AssociationAuthorizations.AddAsync(authorization);

        var year = new AssociationYear
        {
            Code = "2026",
            Name = "Season 2026",
            StartsOn = new DateOnly(today.Year, 1, 1),
            EndsOn = new DateOnly(today.Year, 12, 31),
        };
        year.AssignTenant(world.Tenant);
        await db.AssociationYears.AddAsync(year);

        var membershipType = new AssociationMembershipType
        {
            Code = "STD",
            Name = "Standard",
        };
        membershipType.AssignTenant(world.Tenant);
        await db.AssociationMembershipTypes.AddAsync(membershipType);

        var membership = new AssociationMembership
        {
            MemberId = adultMember.Id,
            YearId = year.Id,
            MembershipTypeId = membershipType.Id,
            Status = AssociationMembership.ActiveStatus,
            CardNumber = "CARD-001",
            CardSequence = 1,
            IssuedOn = today,
            ValidFrom = today.AddMonths(-1),
            ValidTo = today.AddMonths(11),
        };
        membership.AssignTenant(world.Tenant);
        await db.AssociationMemberships.AddAsync(membership);

        var qrCredential = new AssociationCredential
        {
            MemberId = adultMember.Id,
            Kind = AssociationCredential.QrKind,
            PublicId = $"qr{Guid.NewGuid():N}"[..24],
            ExpiresAt = DateTime.UtcNow.AddDays(30),
        };
        qrCredential.AssignTenant(world.Tenant);
        await db.AssociationCredentials.AddAsync(qrCredential);
        var qrPayload = credService.BuildQrPayload(qrCredential);

        var area = new AssociationAccessArea
        {
            Code = "MAIN-HALL",
            Name = "Main Hall",
            Capacity = 50,
            CheckFee = false,
            CheckCertificate = false,
            CheckCourse = false,
            IsActive = true,
        };
        area.AssignTenant(world.Tenant);
        await db.AssociationAccessAreas.AddAsync(area);

        var deviceKey = $"dev_{Guid.NewGuid():N}"[..24];
        const string deviceSecret = "super-secret-device-key-value";
        var device = new AssociationAccessDevice
        {
            AreaId = area.Id,
            Name = "Front Gate",
            DeviceKey = deviceKey,
            SecretHash = AssociationAccessDeviceAuthenticator.HashSecret(deviceSecret),
            Direction = "in",
            IsActive = true,
        };
        device.AssignTenant(world.Tenant);
        await db.AssociationAccessDevices.AddAsync(device);

        var course = new AssociationCourse
        {
            Title = "Pilates",
            Kind = "recurring",
            StartsOn = lessonDate.AddDays(-7),
            EndsOn = today.AddMonths(3),
            Status = AssociationCourse.ActiveStatus,
        };
        course.AssignTenant(world.Tenant);
        await db.AssociationCourses.AddAsync(course);

        var schedule = new AssociationCourseSchedule
        {
            CourseId = course.Id,
            Pattern = AssociationCourseSchedule.DailyPattern,
            StartsAt = new TimeOnly(18, 0),
            EndsAt = new TimeOnly(19, 0),
        };
        schedule.AssignTenant(world.Tenant);
        await db.AssociationCourseSchedules.AddAsync(schedule);

        var instructor = new AssociationCourseInstructor
        {
            CourseId = course.Id,
            MemberId = adultMember.Id,
        };
        instructor.AssignTenant(world.Tenant);
        await db.AssociationCourseInstructors.AddAsync(instructor);

        var enrolment = new AssociationCourseEnrolment
        {
            CourseId = course.Id,
            MemberId = adultMember.Id,
            Status = AssociationCourseEnrolment.EnrolledStatus,
            EnrolledOn = lessonDate.AddDays(-7),
        };
        enrolment.AssignTenant(world.Tenant);
        await db.AssociationCourseEnrolments.AddAsync(enrolment);

        var feeAssignment = new AssociationFeeAssignment
        {
            MemberId = adultMember.Id,
            PayerContactId = adultContact.Id,
            CourseId = course.Id,
            Description = "Annual Fee",
            StartsOn = today.AddDays(-10),
            GrossAmount = 120m,
            NetAmount = 120m,
            Status = AssociationFeeAssignment.ActiveStatus,
        };
        feeAssignment.AssignTenant(world.Tenant);
        await db.AssociationFeeAssignments.AddAsync(feeAssignment);

        var openInstalment = new AssociationFeeInstalment
        {
            FeeAssignmentId = feeAssignment.Id,
            Sequence = 1,
            DueOn = today.AddDays(10),
            Amount = 120m,
            PaidAmount = 0m,
            Status = AssociationFeeInstalment.OpenStatus,
        };
        openInstalment.AssignTenant(world.Tenant);
        await db.AssociationFeeInstalments.AddAsync(openInstalment);

        var meeting = new AssociationMeeting
        {
            Title = "Annual Assembly",
            Body = "assembly",
            Status = "held",
        };
        meeting.AssignTenant(world.Tenant);
        await db.AssociationMeetings.AddAsync(meeting);

        var participant = new AssociationMeetingParticipant
        {
            MeetingId = meeting.Id,
            MemberId = adultMember.Id,
            IsEligibleVoter = true,
        };
        participant.AssignTenant(world.Tenant);
        await db.AssociationMeetingParticipants.AddAsync(participant);

        var ballot = new AssociationBallot
        {
            MeetingId = meeting.Id,
            Question = "Approve budget?",
            Status = AssociationBallot.OpenStatus,
            IsSecret = false,
        };
        ballot.AssignTenant(world.Tenant);
        await db.AssociationBallots.AddAsync(ballot);

        var rawAreaToken = $"area_{Guid.NewGuid():N}";
        var areaToken = new PortalAccessToken(
            adultContact.Id,
            PortalTokenService.HashToken(rawAreaToken),
            AssociationAreaTokenService.TokenType,
            DateTime.UtcNow.AddDays(7),
            isSingleUse: false);
        areaToken.AssignTenant(world.Tenant);
        await db.PortalAccessTokens.AddAsync(areaToken);

        _ = await db.SaveChangesAsync();

        return new AssociationSeed(
            rawAreaToken,
            adultMember.Id,
            minorMember.Id,
            deviceKey,
            deviceSecret,
            qrPayload,
            openInstalment.Id,
            ballot.Id,
            course.Id,
            lessonDate);
    }

    private sealed record AssociationSeed(
        string AdultAreaToken,
        Guid AdultMemberId,
        Guid MinorMemberId,
        string DeviceKey,
        string DeviceSecret,
        string AdultQrPayload,
        Guid OpenInstalmentId,
        Guid BallotId,
        Guid CourseId,
        DateOnly LessonDate);
}
