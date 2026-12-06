// <copyright file="ApiResponseTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.UnitTests.Application.Responses;

public sealed class ApiResponseTests
{
    [Fact]
    public void Success_DefaultMessageWithoutMeta()
    {
        var response = ApiResponse.Success("data");

        Assert.True(response.Success);
        Assert.Equal(ApiResponse.DefaultSuccessMessage, response.Message);
        Assert.Equal("data", response.Data);
        Assert.Null(response.Meta);
    }

    [Fact]
    public void Success_EmptyMeta_IsDropped() =>
        Assert.Null(ApiResponse.Success(1, "ok", new Dictionary<string, object?>(StringComparer.Ordinal)).Meta);

    [Fact]
    public void Success_NonEmptyMeta_IsKept()
    {
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["k"] = "v" };

        var response = ApiResponse.Success<string>(data: null, "custom", meta);

        Assert.Equal("custom", response.Message);
        Assert.Null(response.Data);
        Assert.Same(meta, response.Meta);
    }

    [Fact]
    public void Created_UsesCreatedMessage()
    {
        var response = ApiResponse.Created(42);

        Assert.True(response.Success);
        Assert.Equal(ApiResponse.DefaultCreatedMessage, response.Message);
        Assert.Equal(42, response.Data);
        Assert.Null(response.Meta);
        Assert.Equal("made", ApiResponse.Created(1, "made").Message);
    }

    [Fact]
    public void Paged_ExposesItemsAndPaginationMeta()
    {
        var page = new GridPagedResult<string>(["a", "b"], total: 5, currentPage: 2, perPage: 2);

        var response = ApiResponse.Paged(page, "listed");

        Assert.Equal("listed", response.Message);
        Assert.Same(page.Items, response.Data);
        Assert.NotNull(response.Meta);
        Assert.Equal(5, response.Meta["total"]);
        Assert.Equal(3, response.Meta["last_page"]);
        Assert.Equal(ApiResponse.DefaultSuccessMessage, ApiResponse.Paged(page).Message);
    }

    [Fact]
    public void Paged_NullPage_Throws() =>
        Assert.Throws<ArgumentNullException>(() => ApiResponse.Paged<string>(null!));

    [Fact]
    public void Values_ExposesValuesWithColumnAndTruncatedMeta()
    {
        var result = new GridValuesResult("name", [new GridValue("a", 2)], Truncated: true);

        var response = ApiResponse.Values(result);

        Assert.Equal(ApiResponse.GridValuesMessage, response.Message);
        Assert.Same(result.Values, response.Data);
        Assert.NotNull(response.Meta);
        Assert.Equal("name", response.Meta["column"]);
        Assert.True(Assert.IsType<bool>(response.Meta["truncated"]));
    }

    [Fact]
    public void Values_NullResult_Throws() =>
        Assert.Throws<ArgumentNullException>(() => ApiResponse.Values(null!));
}
