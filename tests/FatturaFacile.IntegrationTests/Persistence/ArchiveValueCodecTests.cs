// <copyright file="ArchiveValueCodecTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Infrastructure.TenantBackups;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// The JSON form of the cells of a backup.
/// </summary>
public sealed class ArchiveValueCodecTests
{
    [Fact]
    public void Values_SurviveAWriteAndARead()
    {
        var moment = new DateTime(2026, 6, 15, 10, 30, 0, 123, DateTimeKind.Utc);
        var offset = new DateTimeOffset(2026, 6, 15, 10, 30, 0, TimeSpan.FromHours(2));
        var guid = Guid.NewGuid();
        object[] values =
        [
            "text", true, false, (byte)7, (sbyte)-7, (short)-300, (ushort)300, 42, 4_000_000_000u, 9_000_000_000L,
            ulong.MaxValue, 1.5f, 2.25d, 12345.678901234567m, guid, moment, offset, TimeSpan.FromMinutes(90),
            new DateOnly(2026, 6, 15), new TimeOnly(10, 30, 15), new byte[] { 1, 2, 3 }, new[] { "a", "b" },
        ];

        var read = RoundTrip([.. values, null, DBNull.Value]);

        Assert.Equal("text", read[0]);
        Assert.True((bool)read[1]);
        Assert.False((bool)read[2]);
        Assert.Equal(7L, read[3]);
        Assert.Equal(-7L, read[4]);
        Assert.Equal(-300L, read[5]);
        Assert.Equal(300L, read[6]);
        Assert.Equal(42L, read[7]);
        Assert.Equal(4_000_000_000L, read[8]);
        Assert.Equal(9_000_000_000L, read[9]);
        Assert.Equal(ulong.MaxValue, read[10]);
        Assert.Equal(1.5d, read[11]);
        Assert.Equal(2.25d, read[12]);
        Assert.Equal(12345.678901234567m, read[13]);
        Assert.Equal(guid, read[14]);
        Assert.Equal(moment, read[15]);
        Assert.Equal(DateTimeKind.Utc, ((DateTime)read[15]).Kind);
        Assert.Equal(offset, read[16]);
        Assert.Equal(TimeSpan.FromMinutes(90), read[17]);
        Assert.Equal(new DateOnly(2026, 6, 15), read[18]);
        Assert.Equal(new TimeOnly(10, 30, 15), read[19]);
        Assert.Equal(new byte[] { 1, 2, 3 }, (byte[])read[20]);
        Assert.Equal(new[] { "a", "b" }, (string[])read[21]);
        Assert.Equal(DBNull.Value, read[22]);
        Assert.Equal(DBNull.Value, read[23]);
    }

    [Fact]
    public void AnUnknownType_IsWrittenAsText()
    {
        var read = RoundTrip(['x']);

        Assert.Equal("x", read[0]);
    }

    [Theory]
    [InlineData("[1]")]
    [InlineData("1.5")]
    [InlineData("{}")]
    [InlineData(/*lang=json,strict*/ "{\"z\":\"1\"}")]
    [InlineData(/*lang=json,strict*/ "{\"g\":1}")]
    [InlineData(/*lang=json,strict*/ "{\"g\":\"not-a-guid\"}")]
    [InlineData(/*lang=json,strict*/ "{\"a\":5}")]
    [InlineData(/*lang=json,strict*/ "{\"b\":\"***\"}")]
    [InlineData(/*lang=json,strict*/ "{\"t\":\"yesterday\"}")]
    public void ADamagedValue_IsRefused(string json)
    {
        using var document = JsonDocument.Parse(json);

        _ = Assert.Throws<JsonException>(() => ArchiveValueCodec.Read(document.RootElement));
    }

    [Fact]
    public void Write_RefusesANullWriter() => Assert.Throws<ArgumentNullException>(() => ArchiveValueCodec.Write(null!, "x"));

    private static object[] RoundTrip(object?[] values)
    {
        using var buffer = new MemoryStream();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartArray();
            foreach (var value in values)
            {
                ArchiveValueCodec.Write(writer, value);
            }

            writer.WriteEndArray();
        }

        using var document = JsonDocument.Parse(buffer.ToArray());
        return [.. document.RootElement.EnumerateArray().Select(ArchiveValueCodec.Read)];
    }
}
