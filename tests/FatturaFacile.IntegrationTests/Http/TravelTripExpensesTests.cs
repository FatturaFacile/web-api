// <copyright file="TravelTripExpensesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using System.Net;
using FatturaFacile.Application.Travel;
using FatturaFacile.Domain.Travel;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using static FatturaFacile.IntegrationTests.Support.TravelTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The expenses linked to a business trip over HTTP, with a stand-in for the expenses feature.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TravelTripExpensesTests(TravelTripExpensesTests.ExpensesFactory factory) : IClassFixture<TravelTripExpensesTests.ExpensesFactory>
{
    /// <summary>An expense is linked when it passes every rule; the list tells which expenses count; unlinking frees the expense.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Expenses_AreLinkedListedAndUnlinked()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelExpenses");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelExpensesForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var trip = await member.CreateAsync(Trips, TripBody("Expenses", "2027-09-10", "2027-09-12"));
        var other = await member.CreateAsync(Trips, TripBody("Other trip", "2027-09-10", "2027-09-12"));
        var path = $"{Trips}/{trip.Id()}/expenses";

        var approved = factory.Expenses.Add(Row(memberId, "EXP-1", new DateOnly(2027, 9, 11), "EUR", "approved") with { AmountGross = 120.50m, MerchantName = "Hotel Roma" });
        var submitted = factory.Expenses.Add(Row(memberId, "EXP-2", new DateOnly(2027, 9, 9), "EUR", "submitted") with { AmountGross = 40m });
        var rejected = factory.Expenses.Add(Row(memberId, "EXP-3", new DateOnly(2027, 9, 10), "EUR", "rejected") with { AmountGross = 10m, MerchantName = "Taxi" });
        var bounds = factory.Expenses.Add(Row(memberId, "EXP-4", new DateOnly(2027, 8, 27), "EUR", "approved") with { AmountGross = 5m, MerchantName = "Ticket" });
        var lateBounds = factory.Expenses.Add(Row(memberId, "EXP-5", new DateOnly(2027, 11, 11), "EUR", "approved") with { AmountGross = 6m, MerchantName = "Fee" });
        var otherEmployee = factory.Expenses.Add(Row(world.Owner, "EXP-6", new DateOnly(2027, 9, 11), "EUR", "approved"));
        var notReimbursable = factory.Expenses.Add(Row(memberId, "EXP-7", new DateOnly(2027, 9, 11), "EUR", "approved") with { IsReimbursable = false });
        var otherCurrency = factory.Expenses.Add(Row(memberId, "EXP-8", new DateOnly(2027, 9, 11), "CHF", "approved"));
        var tooEarly = factory.Expenses.Add(Row(memberId, "EXP-9", new DateOnly(2027, 8, 26), "EUR", "approved"));
        var tooLate = factory.Expenses.Add(Row(memberId, "EXP-10", new DateOnly(2027, 11, 12), "EUR", "approved"));

        foreach (var id in new[] { approved, submitted, bounds, lateBounds })
        {
            using var linked = await member.PostAsJsonAsync(path, new { expense_id = id });
            var data = (await linked.ReadJsonAsync()).GetProperty("data");
            Assert.Equal(HttpStatusCode.Created, linked.StatusCode);
            Assert.Equal(trip.Id(), data.GetProperty("trip_id").GetString());
            Assert.Equal(id.ToString(), data.GetProperty("expense_id").GetString());
        }

        foreach (var id in new[] { rejected, otherEmployee, notReimbursable, otherCurrency, tooEarly, tooLate, approved, Guid.NewGuid() })
        {
            using var refused = await member.PostAsJsonAsync(path, new { expense_id = id });
            Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
            Assert.True((await refused.ReadJsonAsync()).HasError("expense_id"));
        }

        using var elsewhere = await member.PostAsJsonAsync($"{Trips}/{other.Id()}/expenses", new { expense_id = approved });
        using var empty = await member.PostAsJsonAsync(path, new { });
        using var notAnId = await member.PostAsJsonAsync(path, new { expense_id = "expense" });
        using var byReader = await reader.PostAsJsonAsync(path, new { expense_id = approved });
        using var foreignTrip = await stranger.PostAsJsonAsync(path, new { expense_id = approved });
        using var missing = await member.PostAsJsonAsync($"{Trips}/{Guid.NewGuid()}/expenses", new { expense_id = approved });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, elsewhere.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnId.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrip.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        using var listed = await member.GetAsync(path);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(["EXP-4", "EXP-2", "EXP-1", "EXP-5"], rows.Select(r => r.GetProperty("expense_number").GetString()));
        Assert.Equal([true, false, true, true], rows.Select(r => r.GetProperty("counted").GetBoolean()));
        Assert.Equal("Hotel Roma", rows[2].GetProperty("merchant_name").GetString());
        Assert.Equal(120.50m, rows[2].GetProperty("amount").AsDecimal());
        Assert.Equal("2027-09-11", rows[2].GetProperty("date").GetString());
        Assert.Equal("EUR", rows[2].GetProperty("currency").GetString());
        Assert.Equal("submitted", rows[1].GetProperty("status").GetString());
        using var byOwner = await owner.GetAsync(path);
        using var byReaderList = await reader.GetAsync(path);
        using var foreignList = await stranger.GetAsync(path);
        using var missingList = await member.GetAsync($"{Trips}/{Guid.NewGuid()}/expenses");
        Assert.Equal(HttpStatusCode.OK, byOwner.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReaderList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingList.StatusCode);

        using var byReaderUnlink = await reader.DeleteAsync($"{path}/{approved}");
        using var unlinkedOther = await member.DeleteAsync($"{Trips}/{other.Id()}/expenses/{approved}");
        using var unlinked = await member.DeleteAsync($"{path}/{approved}");
        using var again = await member.DeleteAsync($"{path}/{approved}");
        Assert.Equal(HttpStatusCode.Forbidden, byReaderUnlink.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unlinkedOther.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, unlinked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);

        using var relinked = await member.PostAsJsonAsync($"{Trips}/{other.Id()}/expenses", new { expense_id = approved });
        Assert.Equal(HttpStatusCode.Created, relinked.StatusCode);

        await factory.SetTripStatusAsync(trip.Id(), TravelTripStatuses.Submitted);
        using var frozenLink = await member.PostAsJsonAsync(path, new { expense_id = Guid.NewGuid() });
        using var frozenUnlink = await member.DeleteAsync($"{path}/{submitted}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozenLink.StatusCode);
        Assert.True((await frozenLink.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozenUnlink.StatusCode);
    }

    /// <summary>Deleting a draft trip frees its expenses.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DeletingATrip_FreesItsExpenses()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelExpensesDelete");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var trip = await member.CreateAsync(Trips, TripBody("Delete", "2027-09-10", "2027-09-12"));
        var next = await member.CreateAsync(Trips, TripBody("Next", "2027-09-10", "2027-09-12"));
        var expense = factory.Expenses.Add(Row(memberId, "EXP-D", new DateOnly(2027, 9, 11), "EUR", "approved") with { AmountGross = 12m });

        using var linked = await member.PostAsJsonAsync($"{Trips}/{trip.Id()}/expenses", new { expense_id = expense });
        using var deleted = await member.DeleteAsync($"{Trips}/{trip.Id()}");
        using var relinked = await member.PostAsJsonAsync($"{Trips}/{next.Id()}/expenses", new { expense_id = expense });

        Assert.Equal(HttpStatusCode.Created, linked.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.Created, relinked.StatusCode);
        Assert.Equal(0, await factory.CountTripRowsAsync<TravelTripExpense>(trip.Id(), deleted: false));
        Assert.Equal(1, await factory.CountTripRowsAsync<TravelTripExpense>(trip.Id(), deleted: true));
    }

    private static TravelExpenseInfo Row(Guid userId, string number, DateOnly date, string currency, string status) =>
        new(Guid.NewGuid(), userId, number, date, MerchantName: null, AmountGross: 1m, currency, status, IsReimbursable: true);

    /// <summary>A host whose expenses come from an in-memory stand-in.</summary>
    public sealed class ExpensesFactory : ApiFactory
    {
        /// <summary>Gets the stand-in of the expenses feature.</summary>
        public FakeExpenses Expenses { get; } = new();

        /// <inheritdoc/>
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            ArgumentNullException.ThrowIfNull(builder);
            base.ConfigureWebHost(builder);
            _ = builder.ConfigureServices(services => services.AddSingleton<ITravelExpenseSource>(Expenses));
        }
    }

    /// <summary>The expenses of the stand-in.</summary>
    public sealed class FakeExpenses : ITravelExpenseSource
    {
        private readonly ConcurrentDictionary<Guid, TravelExpenseInfo> _rows = new();

        /// <summary>Adds an expense.</summary>
        /// <param name="expense">The expense.</param>
        /// <returns>The identifier.</returns>
        public Guid Add(TravelExpenseInfo expense)
        {
            ArgumentNullException.ThrowIfNull(expense);
            _rows[expense.Id] = expense;
            return expense.Id;
        }

        /// <inheritdoc/>
        public Task<TravelExpenseInfo?> FindAsync(Guid expenseId, CancellationToken cancellationToken) =>
            Task.FromResult(_rows.TryGetValue(expenseId, out var row) ? row : null);

        /// <inheritdoc/>
        public Task<IReadOnlyList<TravelExpenseInfo>> ListAsync(IReadOnlyCollection<Guid> expenseIds, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<TravelExpenseInfo>>([.. expenseIds.Where(_rows.ContainsKey).Select(id => _rows[id])]);
    }
}
