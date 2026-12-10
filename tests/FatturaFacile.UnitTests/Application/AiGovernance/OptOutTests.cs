// <copyright file="OptOutTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.OptOuts;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiGovernance;

public sealed class OptOutTests
{
    private readonly AiGovernanceHarness _h = new();

    [Fact]
    public async Task Register_StoresTheObjectionOfAUserAMemberAndOfAPersonOfTheRegistry()
    {
        var member = _h.AddMember();
        var customer = _h.AddCustomer("Rossi", "Mario");
        var supplier = _h.AddSupplier("Acme SA");

        var user = await _h.OptOuts.RegisterAsync(OptOutSubjectTypes.User, member, "private", default);
        var employee = await _h.OptOuts.RegisterAsync(OptOutSubjectTypes.Employee, member, null, default);
        var contact = await _h.OptOuts.RegisterAsync(OptOutSubjectTypes.Customer, customer, null, default);
        var vendor = await _h.OptOuts.RegisterAsync(OptOutSubjectTypes.Supplier, supplier, "no ai", default);

        Assert.Equal(4, _h.OptOutRows.Added.Count);
        Assert.Equal("private", user.Reason);
        Assert.Equal(_h.UserId, user.OptedOutBy);
        Assert.Equal(AiGovernanceHarness.Now, user.OptedOutAt);
        Assert.True(user.IsActive);
        Assert.Equal(customer, contact.SubjectId);
        Assert.Equal(OptOutSubjectTypes.Employee, employee.SubjectType);
        Assert.Equal("no ai", vendor.Reason);
    }

    [Fact]
    public async Task Register_IsIdempotentAndReturnsTheObjectionInForce()
    {
        var member = _h.AddMember();
        var first = await _h.OptOuts.RegisterAsync(OptOutSubjectTypes.User, member, "first", default);

        var again = await _h.OptOuts.RegisterAsync(OptOutSubjectTypes.User, member, "second", default);

        Assert.Same(first, again);
        Assert.Equal("first", again.Reason);
        Assert.Same(first, await _h.OptOuts.FindActiveAsync(OptOutSubjectTypes.User, member, default));
    }

    [Fact]
    public async Task Register_StartsANewObjectionAfterTheFormerOneWasRevoked()
    {
        var member = _h.AddMember();
        var old = _h.AddOptOut(OptOutSubjectTypes.User, member, o => _ = o.Revoke(AiGovernanceHarness.Now, _h.UserId));

        var fresh = await _h.OptOuts.RegisterAsync(OptOutSubjectTypes.User, member, null, default);

        Assert.NotSame(old, fresh);
        Assert.True(fresh.IsActive);
    }

    [Theory]
    [InlineData(OptOutSubjectTypes.User)]
    [InlineData(OptOutSubjectTypes.Employee)]
    [InlineData(OptOutSubjectTypes.Customer)]
    [InlineData(OptOutSubjectTypes.Supplier)]
    public async Task Register_RefusesASubjectThatDoesNotBelongToTheCompany(string type)
    {
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _h.OptOuts.RegisterAsync(type, Guid.NewGuid(), null, default));

        Assert.Equal(OptOutService.SubjectNotFoundCode, error.Code);
        Assert.Equal(type, error.Parameters!["subject"]);
    }

    [Fact]
    public async Task Register_RefusesAMemberOfAnotherCompany()
    {
        var stranger = Guid.NewGuid();
        _h.Memberships.Items.Add(new TenantMembership(Guid.NewGuid(), stranger));

        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _h.OptOuts.RegisterAsync(OptOutSubjectTypes.User, stranger, null, default));
    }

    [Fact]
    public async Task Revoke_KeepsTheRowAndTheFirstWithdrawal()
    {
        var optOut = _h.AddOptOut(OptOutSubjectTypes.User, Guid.NewGuid());

        _h.OptOuts.Revoke(optOut);
        var first = optOut.RevokedAt;
        _h.Clock.SetupGet(c => c.UtcNow).Returns(AiGovernanceHarness.Now.AddDays(1));
        _h.OptOuts.Revoke(optOut);

        Assert.Equal(AiGovernanceHarness.Now, first);
        Assert.Equal(first, optOut.RevokedAt);
        Assert.Equal(_h.UserId, optOut.RevokedBy);
        Assert.Null(await _h.OptOuts.FindActiveAsync(OptOutSubjectTypes.User, optOut.SubjectId, default));
        Assert.Throws<ArgumentNullException>(() => _h.OptOuts.Revoke(null!));
    }

    [Fact]
    public async Task Require_FindsAnObjectionOrFailsWith404()
    {
        var optOut = _h.AddOptOut(OptOutSubjectTypes.User, Guid.NewGuid());

        Assert.Same(optOut, await _h.OptOuts.RequireAsync(optOut.Id, default));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _h.OptOuts.RequireAsync(Guid.NewGuid(), default));
    }

    [Fact]
    public async Task Create_RegistersTheObjectionAndSaves()
    {
        var customer = _h.AddCustomer("Rossi", "Mario");
        var handler = new CreateOptOutCommandHandler(_h.OptOuts, _h.UnitOfWork.Object);

        var dto = await handler.Handle(new CreateOptOutCommand(OptOutSubjectTypes.Customer, customer, "gdpr"), default);

        Assert.Equal(1, _h.Saves);
        Assert.Equal(customer, dto.SubjectId);
        Assert.Equal("customer", dto.SubjectType);
        Assert.Equal("gdpr", dto.Reason);
        Assert.True(dto.IsActive);
        Assert.Equal(_h.UserId, dto.OptedOutBy);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Revoke_Command_WithdrawsTheObjectionAndKeepsTheRow()
    {
        var optOut = _h.AddOptOut(OptOutSubjectTypes.Customer, Guid.NewGuid());
        var handler = new RevokeOptOutCommandHandler(_h.OptOuts, _h.UnitOfWork.Object);

        var dto = await handler.Handle(new RevokeOptOutCommand(optOut.Id), default);
        var again = await handler.Handle(new RevokeOptOutCommand(optOut.Id), default);

        Assert.False(dto.IsActive);
        Assert.Equal(AiGovernanceHarness.Now, dto.RevokedAt);
        Assert.Equal(dto.RevokedAt, again.RevokedAt);
        Assert.Single(_h.OptOutRows.Items);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RevokeOptOutCommand(Guid.NewGuid()), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Status_TellsWhetherASubjectObjectedAndIgnoresWhatItCannotRead()
    {
        var subject = Guid.NewGuid();
        _ = _h.AddOptOut(OptOutSubjectTypes.Supplier, subject);
        var handler = new GetOptOutStatusQueryHandler(_h.OptOuts);

        var yes = await handler.Handle(new GetOptOutStatusQuery("supplier", subject.ToString()), default);
        var otherKind = await handler.Handle(new GetOptOutStatusQuery("customer", subject.ToString()), default);
        var unknownKind = await handler.Handle(new GetOptOutStatusQuery("robot", subject.ToString()), default);
        var noKind = await handler.Handle(new GetOptOutStatusQuery(null, subject.ToString()), default);
        var junk = await handler.Handle(new GetOptOutStatusQuery("supplier", "junk"), default);

        Assert.True(yes.OptedOut);
        Assert.Equal(subject, yes.OptOut!.SubjectId);
        Assert.All([otherKind, unknownKind, noKind, junk], status => Assert.False(status.OptedOut));
        Assert.All([otherKind, unknownKind, noKind, junk], status => Assert.Null(status.OptOut));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Self_ShowsTheOwnObjectionOnly()
    {
        var handler = new GetSelfOptOutQueryHandler(_h.OptOuts, _h.User.Object);
        _ = _h.AddOptOut(OptOutSubjectTypes.User, Guid.NewGuid());

        Assert.False((await handler.Handle(new GetSelfOptOutQuery(), default)).OptedOut);
        _ = _h.AddOptOut(OptOutSubjectTypes.User, _h.UserId);
        Assert.True((await handler.Handle(new GetSelfOptOutQuery(), default)).OptedOut);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Self_RequiresASignedInUser()
    {
        _h.User.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => new GetSelfOptOutQueryHandler(_h.OptOuts, _h.User.Object).Handle(new GetSelfOptOutQuery(), default));
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => new UpdateSelfOptOutCommandHandler(_h.OptOuts, _h.User.Object, _h.UnitOfWork.Object).Handle(new UpdateSelfOptOutCommand(true, null), default));
    }

    [Fact]
    public async Task Self_ObjectsAndAcceptsAgain()
    {
        _h.Memberships.Items.Add(new TenantMembership(_h.TenantId, _h.UserId));
        var handler = new UpdateSelfOptOutCommandHandler(_h.OptOuts, _h.User.Object, _h.UnitOfWork.Object);

        var objected = await handler.Handle(new UpdateSelfOptOutCommand(true, "my data"), default);
        var accepted = await handler.Handle(new UpdateSelfOptOutCommand(false, null), default);
        var nothing = await handler.Handle(new UpdateSelfOptOutCommand(false, null), default);

        Assert.True(objected.OptedOut);
        Assert.Equal("my data", objected.OptOut!.Reason);
        Assert.False(accepted.OptedOut);
        Assert.Null(accepted.OptOut);
        Assert.False(nothing.OptedOut);
        Assert.False(_h.OptOutRows.Items.Single().IsActive);
        Assert.Equal(_h.UserId, _h.OptOutRows.Items.Single().RevokedBy);
        Assert.Equal(3, _h.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task List_PagesTheRegistryNewestFirstAndFiltersIt()
    {
        var subject = Guid.NewGuid();
        _ = _h.AddOptOut(OptOutSubjectTypes.User, Guid.NewGuid(), o => o.OptedOutAt = AiGovernanceHarness.Now.AddDays(-2));
        var withdrawn = _h.AddOptOut(OptOutSubjectTypes.Customer, subject, o =>
        {
            o.OptedOutAt = AiGovernanceHarness.Now.AddDays(-1);
            _ = o.Revoke(AiGovernanceHarness.Now, null);
        });
        var newest = _h.AddOptOut(OptOutSubjectTypes.Supplier, Guid.NewGuid());
        var handler = new ListOptOutsQueryHandler(_h.OptOutRows, new GridQuery(new FakeQueryExecutor()));

        var all = await handler.Handle(new ListOptOutsQuery(new GridRequest(page: 1, perPage: 2), new OptOutFilter()), default);
        var inactive = await handler.Handle(new ListOptOutsQuery(GridRequest.Default, new OptOutFilter(Active: "false")), default);
        var active = await handler.Handle(new ListOptOutsQuery(GridRequest.Default, new OptOutFilter(Active: "1")), default);
        var bySubject = await handler.Handle(new ListOptOutsQuery(GridRequest.Default, new OptOutFilter(SubjectType: "customer", SubjectId: subject.ToString())), default);

        Assert.Equal(3, all.Page!.Total);
        Assert.Equal([newest.Id, withdrawn.Id], Ids(all));
        Assert.Equal([withdrawn.Id], Ids(inactive));
        Assert.Equal(2, active.Page!.Total);
        Assert.Equal([withdrawn.Id], Ids(bySubject));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public void Filter_IgnoresAValueItCannotRead()
    {
        _ = _h.AddOptOut(OptOutSubjectTypes.User, Guid.NewGuid());

        Assert.Single(new OptOutFilter(SubjectId: "junk", Active: "maybe").Apply(_h.OptOutRows.Query()));
        Assert.Single(new OptOutFilter(SubjectType: " ").Apply(_h.OptOutRows.Query()));
        Assert.Empty(new OptOutFilter(SubjectType: "customer").Apply(_h.OptOutRows.Query()));
        Assert.Throws<ArgumentNullException>(() => new OptOutFilter().Apply(null!));
    }

    [Fact]
    public async Task Validators_ReportTheFieldsOfEveryEndpoint()
    {
        var list = new ListOptOutsQueryValidator();
        var create = new CreateOptOutCommandValidator();
        var self = new UpdateSelfOptOutCommandValidator();

        Assert.True((await list.ValidateAsync(new ListOptOutsQuery(GridRequest.Default, new OptOutFilter("user", Guid.NewGuid().ToString(), "true")))).IsValid);
        Assert.True((await list.ValidateAsync(new ListOptOutsQuery(GridRequest.Default, new OptOutFilter()))).IsValid);
        var badList = await list.ValidateAsync(new ListOptOutsQuery(GridRequest.Default, new OptOutFilter("robot", "junk", "maybe")));
        Assert.Equal(["active", "subject_id", "subject_type"], Fields(badList));

        Assert.True((await create.ValidateAsync(new CreateOptOutCommand("user", Guid.NewGuid(), "why"))).IsValid);
        var missing = await create.ValidateAsync(new CreateOptOutCommand(null, null, new string('x', 501)));
        Assert.Equal(["Reason", "subject_id", "subject_type"], Fields(missing));
        var unknown = await create.ValidateAsync(new CreateOptOutCommand("robot", Guid.NewGuid(), null));
        Assert.Equal("subject_type", Assert.Single(unknown.Errors).PropertyName);

        Assert.True((await self.ValidateAsync(new UpdateSelfOptOutCommand(false, null))).IsValid);
        var invalid = await self.ValidateAsync(new UpdateSelfOptOutCommand(null, new string('x', 501)));
        Assert.Equal(["Reason", "opted_out"], Fields(invalid));
    }

    [Fact]
    public void Dtos_RefuseNull() => Assert.Throws<ArgumentNullException>(() => OptOutDto.From(null!));

    [Fact]
    public void Listing_ExposesTheColumnsOfTheRegistry() => Assert.NotNull(OptOutListing.Columns);

    private static Guid[] Ids(GridResult<OptOutDto> result) => [.. result.Page!.Items.Select(o => o.Id)];

    private static string[] Fields(FluentValidation.Results.ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
