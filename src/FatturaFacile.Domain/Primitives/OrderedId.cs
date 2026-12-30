// <copyright file="OrderedId.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Primitives;

/// <summary>
/// Issues UUIDv7 identifiers that grow with every call. <see cref="Guid.CreateVersion7()"/> orders them only to the
/// millisecond, while the lines of a document are created within one and are listed by identifier.
/// </summary>
internal static class OrderedId
{
    private const int CounterLimit = 0x1000;

    private static readonly Lock Gate = new();

    private static long _millisecond;

    private static int _counter;

    /// <summary>
    /// Issues the next identifier.
    /// </summary>
    /// <returns>A UUIDv7 that sorts after every identifier issued before it by this process.</returns>
    public static Guid Next()
    {
        long millisecond;
        int counter;
        lock (Gate)
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            if (now > _millisecond)
            {
                _millisecond = now;
                _counter = 0;
            }
            else
            {
                // Within the same millisecond the 12 bits after the version count up, borrowing from the next one when full
                _counter = (_counter + 1) % CounterLimit;
                _millisecond += _counter == 0 ? 1 : 0;
            }

            millisecond = _millisecond;
            counter = _counter;
        }

        Span<byte> bytes = stackalloc byte[16];
        _ = Guid.CreateVersion7(DateTimeOffset.FromUnixTimeMilliseconds(millisecond)).TryWriteBytes(bytes, bigEndian: true, out _);
        bytes[6] = (byte)(0x70 | (counter >> 8));
        bytes[7] = (byte)counter;
        return new Guid(bytes, bigEndian: true);
    }
}
