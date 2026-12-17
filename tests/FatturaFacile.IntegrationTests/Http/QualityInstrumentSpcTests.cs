// <copyright file="QualityInstrumentSpcTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Quality;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Measuring instruments, calibrations and SPC characteristics over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class QualityInstrumentSpcTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/quality";
    private const string Instruments = $"{Root}/instruments";
    private const string Characteristics = $"{Root}/spc/characteristics";

    /// <summary>Instruments are registered, listed by due date, changed and retired.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Instruments_AreRegistered_Filtered_Changed_AndRetired()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityInstrument");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var first = await client.CreateAsync(Instruments, new { code = "CAL-1", name = "Caliper", calibration_interval_days = 365, tolerance = 0.02 });
        var second = (await client.CreateAsync(Instruments, new { code = "CAL-2", name = "Gauge", calibration_interval_days = 20 })).Id();
        using var invalid = await client.PostAsJsonAsync(Instruments, new { range_min = 5, range_max = 1, tolerance = -1, calibration_interval_days = 4000 });
        using var duplicate = await client.PostAsJsonAsync(Instruments, new { code = "CAL-1", name = "x", calibration_interval_days = 1 });
        using var denied = await reader.PostAsJsonAsync(Instruments, new { code = "x", name = "x", calibration_interval_days = 1 });
        using var changed = await client.PutAsJsonAsync($"{Instruments}/{first.Id()}", new { location = "Lab" });
        using var renamedToTaken = await client.PutAsJsonAsync($"{Instruments}/{second}", new { code = "CAL-1" });
        using var calibrated = await client.PostAsJsonAsync($"{Instruments}/{second}/calibrations", new { calibrated_on = Today(), result = "pass" });
        using var overdue = await client.GetAtAsync($"{Instruments}?calibration=overdue");
        using var dueSoon = await client.GetAtAsync($"{Instruments}?calibration=due_soon&status=active");
        using var retired = await client.PostAtAsync($"{Instruments}/{second}/retire");
        using var afterRetirement = await client.PostAsJsonAsync($"{Instruments}/{second}/calibrations", new { calibrated_on = Today(), result = "pass" });
        using var shown = await reader.GetAtAsync($"{Instruments}/{first.Id()}");
        using var missing = await client.GetAtAsync($"{Instruments}/{Guid.NewGuid()}");

        Assert.Equal("overdue", first.GetProperty("calibration_status").GetString());
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "code", "name", "range_max", "tolerance", "calibration_interval_days" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal("Lab", (await changed.ReadJsonAsync()).GetProperty("data").GetProperty("location").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, renamedToTaken.StatusCode);
        Assert.Equal(HttpStatusCode.Created, calibrated.StatusCode);
        Assert.Equal(["CAL-1"], (await overdue.ReadJsonAsync()).Strings("code"));
        Assert.Equal(["CAL-2"], (await dueSoon.ReadJsonAsync()).Strings("code"));
        Assert.Equal("retired", (await retired.ReadJsonAsync()).GetProperty("data").GetProperty("calibration_status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, afterRetirement.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>An out of tolerance calibration quarantines, raises a non-conformity and reports the suspect samples.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Calibrations_CheckConformity_Quarantine_AndReportTheImpact()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityCalibration");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var instrument = (await client.CreateAsync(Instruments, new { code = "M-1", name = "Meter", calibration_interval_days = 100, tolerance = 0.1 })).Id();
        var calibrations = $"{Instruments}/{instrument}/calibrations";
        var characteristic = (await client.CreateAsync(Characteristics, new { code = "D1", name = "Diameter", subgroup_size = 2, instrument_id = instrument })).Id();

        using var invalid = await client.PostAsJsonAsync(calibrations, new { result = "x", expanded_uncertainty = 1, certificate_document_id = Guid.NewGuid() });
        using var early = await client.PostAsJsonAsync(calibrations, new { calibrated_on = "2026-01-10", next_due_on = "2026-01-01", result = "pass" });
        using var exceeded = await client.PostAsJsonAsync(calibrations, new { calibrated_on = "2026-01-10", result = "pass", as_found_error = -0.2 });
        using var guarded = await client.PostAsJsonAsync(calibrations, new { calibrated_on = "2026-01-10", result = "pass", as_found_error = 0.08, expanded_uncertainty = 0.05, coverage_factor = 2, decision_rule = "guard_band" });
        var passed = await client.CreateAsync(calibrations, new { calibrated_on = "2026-01-10", result = "pass", as_found_error = 0.01 });
        _ = await AddSamplesAsync(world.Tenant, Guid.Parse(characteristic), Guid.Parse(instrument));
        var failed = await client.CreateAsync(calibrations, new { calibrated_on = "2026-03-01", result = "out_of_tolerance", as_found_error = 0.5 });
        var backDated = await client.CreateAsync(calibrations, new { calibrated_on = "2025-01-01", result = "adjusted" });
        using var state = await client.GetAtAsync($"{Instruments}/{instrument}");
        using var history = await client.GetAtAsync(calibrations);
        using var impact = await client.GetAtAsync($"{Root}/calibrations/{failed.Id()}/impact");
        using var oldest = await client.GetAtAsync($"{Root}/calibrations/{backDated.Id()}/impact");
        using var missing = await client.GetAtAsync($"{Root}/calibrations/{Guid.NewGuid()}/impact");
        using var locked = await client.PutAsJsonAsync($"{Characteristics}/{characteristic}", new { subgroup_size = 3 });

        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "calibrated_on", "result", "coverage_factor", "certificate_document_id" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, exceeded.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, guarded.StatusCode);
        Assert.Equal("2026-04-20", passed.GetProperty("next_due_on").GetString());
        Assert.NotEqual(JsonValueKind.Null, failed.GetProperty("nonconformity_id").ValueKind);
        var current = (await state.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("quarantined", current.GetProperty("status").GetString());
        Assert.Equal("2026-03-01", current.GetProperty("last_calibrated_on").GetString());
        Assert.Equal(3, (await history.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var report = (await impact.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("2026-01-10", report.GetProperty("from").GetString());
        Assert.Equal(1, report.GetProperty("sample_count").GetInt32());
        Assert.Equal("D1", report.GetProperty("characteristics")[0].GetProperty("code").GetString());
        Assert.Equal("LOT-2", report.GetProperty("characteristics")[0].GetProperty("lots")[0].GetString());
        Assert.Equal(0, (await oldest.ReadJsonAsync()).GetProperty("data").GetProperty("sample_count").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
    }

    /// <summary>Characteristics are created, changed, archived and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Characteristics_AreCreated_Listed_Changed_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualitySpc");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var first = await client.CreateAsync(Characteristics, new { code = "A", name = "Width", subgroup_size = 5, lower_spec_limit = 1, upper_spec_limit = 2 });
        var item = $"{Characteristics}/{first.Id()}";
        _ = await client.CreateAsync(Characteristics, new { code = "B", name = "Height", subgroup_size = 3 });
        using var invalid = await client.PostAsJsonAsync(Characteristics, new { subgroup_size = 11, instrument_id = Guid.NewGuid() });
        using var duplicate = await client.PostAsJsonAsync(Characteristics, new { code = "A", name = "x", subgroup_size = 2 });
        using var inverted = await client.PutAsJsonAsync(item, new { lower_spec_limit = 3 });
        using var badStatus = await client.PutAsJsonAsync(item, new { status = "x" });
        using var denied = await reader.DeleteAtAsync(item);
        using var archived = await client.PutAsJsonAsync(item, new { status = "archived", subgroup_size = 4 });
        using var listed = await client.GetAtAsync($"{Characteristics}?status=active");
        using var shown = await reader.GetAtAsync(item);
        using var deleted = await client.DeleteAtAsync(item);
        using var gone = await client.GetAtAsync(item);
        using var reused = await client.PostAsJsonAsync(Characteristics, new { code = "A", name = "Width", subgroup_size = 2 });

        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "code", "name", "subgroup_size", "instrument_id" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inverted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal("archived", (await archived.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(["B"], (await listed.ReadJsonAsync()).Strings("code"));
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reused.StatusCode);
    }

    private static string Today() => DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    private Task<int> AddSamplesAsync(Guid tenant, Guid characteristic, Guid instrument) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            foreach (var (month, lot) in new[] { (1, "LOT-1"), (2, "LOT-2") })
            {
                var sample = new QualitySpcSample
                {
                    CharacteristicId = characteristic,
                    InstrumentId = instrument,
                    SampledAt = new DateTime(2026, month, month == 1 ? 10 : 5, 12, 0, 0, DateTimeKind.Utc),
                    Lot = lot,
                };
                sample.AssignTenant(tenant);
                _ = ctx.Add(sample);
            }

            return await ctx.SaveChangesAsync();
        });
}
