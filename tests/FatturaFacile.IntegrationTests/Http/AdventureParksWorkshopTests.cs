// <copyright file="AdventureParksWorkshopTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdventureParksWorkshopTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Workshops = AdventureParksTestSupport.Root + "/workshops";

    private static readonly string[] StandardCodes = ["BEES", "BREAD_GRAIN", "GARDEN", "JUNIOR_ADVENTURE"];

    [Fact]
    public async Task TheStandardCatalogueIsSeenByEveryTenantInTheLanguageOfTheRequest()
    {
        var world = await factory.SeedAdventureParksWorldAsync("WorkshopCatalogue");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        reader.DefaultRequestHeaders.Add("X-Language-Code", "it");
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        using var german = await factory.CreateBearerClientAsync(world.OwnerEmail);
        german.DefaultRequestHeaders.Add("X-Language-Code", "de");
        using var french = await factory.CreateBearerClientAsync(world.ManagerEmail);
        french.DefaultRequestHeaders.Add("X-Language-Code", "fr");
        using var english = await factory.CreateBearerClientAsync(world.OperatorEmail);
        english.DefaultRequestHeaders.Add("X-Language-Code", "en");

        var italian = await (await reader.GetAtAsync(Workshops)).ReadJsonAsync();
        var theirs = await (await foreign.GetAtAsync(Workshops)).ReadJsonAsync();
        var inGerman = await (await german.GetAtAsync(Workshops)).ReadJsonAsync();
        var inFrench = await (await french.GetAtAsync(Workshops)).ReadJsonAsync();
        var inEnglish = await (await english.GetAtAsync(Workshops)).ReadJsonAsync();

        Assert.Equal(StandardCodes, italian.Strings("code"));
        Assert.Equal(StandardCodes, theirs.Strings("code"));
        Assert.Equal("Il mondo delle api", italian.Strings("name")[0]);
        Assert.Equal("Die Welt der Bienen", inGerman.Strings("name")[0]);
        Assert.Equal("Le monde des abeilles", inFrench.Strings("name")[0]);
        Assert.Equal("The world of bees", inEnglish.Strings("name")[0]);
        var bees = italian.GetProperty("data")[0];
        Assert.Equal(90, bees.GetProperty("duration_minutes").GetInt32());
        Assert.Equal(25, bees.GetProperty("max_participants").GetInt32());
        Assert.Equal(7m, bees.GetProperty("price_per_student").GetDecimal());
        Assert.True(bees.GetProperty("is_standard").GetBoolean());
        Assert.True(bees.GetProperty("is_active").GetBoolean());
        Assert.Equal("The world of bees", bees.GetProperty("name_translations").GetProperty("en").GetString());
        Assert.Contains("miele", bees.GetProperty("description_translations").GetProperty("it").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ChangingAStandardWorkshopGivesTheCompanyItsOwnCopy_AndOtherCompaniesKeepTheStandardOne()
    {
        var world = await factory.SeedAdventureParksWorldAsync("WorkshopCopy");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var bread = (await (await manager.GetAtAsync(Workshops)).ReadJsonAsync()).Workshop("BREAD_GRAIN");

        using var first = await manager.PutAsJsonAsync($"{Workshops}/{bread.Id()}", new { price_per_student = 9.5, is_active = false, name_translations = new { en = "Bread" } });
        var copy = (await first.ReadJsonAsync()).GetProperty("data");
        using var second = await manager.PutAsJsonAsync($"{Workshops}/{bread.Id()}", new { duration_minutes = 100 });
        var again = (await second.ReadJsonAsync()).GetProperty("data");
        var own = await (await manager.GetAtAsync(Workshops)).ReadJsonAsync();
        var theirs = await (await foreign.GetAtAsync(Workshops)).ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.NotEqual(bread.Id(), copy.Id());
        Assert.False(copy.GetProperty("is_standard").GetBoolean());
        Assert.False(copy.GetProperty("is_active").GetBoolean());
        Assert.Equal(9.5m, copy.GetProperty("price_per_student").GetDecimal());
        Assert.Equal(120, copy.GetProperty("duration_minutes").GetInt32());
        Assert.Equal("Bread", copy.GetProperty("name_translations").GetProperty("en").GetString());
        Assert.Equal(copy.Id(), again.Id());
        Assert.Equal(100, again.GetProperty("duration_minutes").GetInt32());
        Assert.Equal(StandardCodes, own.Strings("code"));
        var ownBread = own.Workshop("BREAD_GRAIN");
        Assert.Equal(copy.Id(), ownBread.Id());
        var theirBread = theirs.Workshop("BREAD_GRAIN");
        Assert.Equal(bread.Id(), theirBread.Id());
        Assert.Equal(8m, theirBread.GetProperty("price_per_student").GetDecimal());
        Assert.True(theirBread.GetProperty("is_standard").GetBoolean());
    }

    [Fact]
    public async Task ACompanyCreatesUpdatesAndDeletesItsOwnWorkshops()
    {
        var world = await factory.SeedAdventureParksWorldAsync("WorkshopOwn");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        manager.DefaultRequestHeaders.Add("X-Language-Code", "it");
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);

        using var created = await manager.PostAsJsonAsync(Workshops, new
        {
            code = "pony_ride",
            duration_minutes = 60,
            max_participants = 10,
            price_per_student = 5.555,
            name_translations = new { it = "Pony", en = "Pony ride" },
            description_translations = Array.Empty<string>(),
        });
        var workshop = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Workshops}/{workshop.Id()}";
        using var duplicate = await manager.PostAsJsonAsync(Workshops, new { code = "PONY_RIDE", duration_minutes = 60, max_participants = 10, price_per_student = 5 });
        using var overStandard = await manager.PostAsJsonAsync(Workshops, new { code = "bees", duration_minutes = 60, max_participants = 10, price_per_student = 5 });
        using var updated = await manager.PutAsJsonAsync(path, new { price_per_student = 6, description_translations = new { en = "Ride" }, name_translations = (object?)null });
        using var foreignUpdate = await foreign.PutAsJsonAsync(path, new { duration_minutes = 20 });
        using var foreignDelete = await foreign.DeleteAtAsync(path);
        using var deleted = await manager.DeleteAtAsync(path);
        using var deletedAgain = await manager.DeleteAtAsync(path);
        using var recreated = await manager.PostAsJsonAsync(Workshops, new { code = "PONY_RIDE", duration_minutes = 60, max_participants = 10, price_per_student = 5 });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("PONY_RIDE", workshop.GetProperty("code").GetString());
        Assert.Equal(5.56m, workshop.GetProperty("price_per_student").GetDecimal());
        Assert.Equal("Pony", workshop.GetProperty("name").GetString());
        Assert.True(workshop.GetProperty("is_active").GetBoolean());
        Assert.Empty(workshop.GetProperty("description_translations").EnumerateObject());
        Assert.Equal("workshop_code_taken", await duplicate.ProblemCodeAsync());
        Assert.Equal("PONY_RIDE", (await duplicate.ReadJsonAsync()).GetProperty("context").GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Created, overStandard.StatusCode);
        var changed = (await updated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(6m, changed.GetProperty("price_per_student").GetDecimal());
        Assert.Equal("PONY_RIDE", changed.GetProperty("name").GetString());
        Assert.Equal("Ride", changed.GetProperty("description_translations").GetProperty("en").GetString());
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal("adventure_parks_workshop_not_found", await deletedAgain.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Created, recreated.StatusCode);
    }

    [Fact]
    public async Task AStandardWorkshopCannotBeDeleted_AndUnknownOnesAreNotFound()
    {
        var world = await factory.SeedAdventureParksWorldAsync("WorkshopDelete");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var garden = (await (await manager.GetAtAsync(Workshops)).ReadJsonAsync()).Workshop("GARDEN");

        using var refused = await manager.DeleteAtAsync($"{Workshops}/{garden.Id()}");
        using var missing = await manager.DeleteAtAsync($"{Workshops}/{Guid.CreateVersion7()}");
        using var missingUpdate = await manager.PutAsJsonAsync($"{Workshops}/{Guid.CreateVersion7()}", new { duration_minutes = 20 });

        var refusal = await refused.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("workshop_global", refusal.GetProperty("code").GetString());
        Assert.Equal("GARDEN", refusal.GetProperty("context").GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingUpdate.StatusCode);
    }

    [Fact]
    public async Task Workshops_AreValidated()
    {
        var world = await factory.SeedAdventureParksWorldAsync("WorkshopInvalid");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var own = await manager.CreateAsync(Workshops, new { code = "OWN_ONE", duration_minutes = 60, max_participants = 10, price_per_student = 5 });
        var path = $"{Workshops}/{own.Id()}";

        using var empty = await manager.PostAsJsonAsync(Workshops, new { });
        using var invalid = await manager.PostAsJsonAsync(Workshops, new
        {
            code = "a-",
            duration_minutes = 5,
            max_participants = 0,
            price_per_student = 10000,
            name_translations = new { it = new string('x', 151) },
            description_translations = new { it = new string('x', 2001) },
            is_active = (bool?)null,
        });
        using var codeChange = await manager.PutAsJsonAsync(path, new { code = "OTHER" });
        using var nullNumber = await manager.PutAsJsonAsync(path, new { duration_minutes = (int?)null, max_participants = 501, price_per_student = -1 });
        using var textName = await manager.PutAsJsonAsync(path, new { name_translations = "text" });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.All(new[] { "code", "duration_minutes", "max_participants", "price_per_student" }, field => Assert.True(emptyBody.HasError(field), field));
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.All(
            new[] { "code", "duration_minutes", "max_participants", "price_per_student", "is_active", "name_translations.it", "description_translations.it" },
            field => Assert.True(invalidBody.HasError(field), field));
        Assert.True((await codeChange.ReadJsonAsync()).HasError("code"));
        var nullBody = await nullNumber.ReadJsonAsync();
        Assert.All(new[] { "duration_minutes", "max_participants", "price_per_student" }, field => Assert.True(nullBody.HasError(field), field));
        Assert.True((await textName.ReadJsonAsync()).HasError("name_translations"));
    }
}
