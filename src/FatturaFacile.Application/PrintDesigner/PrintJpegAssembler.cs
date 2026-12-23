// <copyright file="PrintJpegAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Turns the coefficients of a JPEG picture into 8-bit samples: inverse DCT, reduction of 12-bit samples, upsampling and the conversion of YCbCr,
/// CMYK and YCCK to RGB (the CMYK conversion is the naive one, without a colour profile).
/// </summary>
internal static class PrintJpegAssembler
{
    private static readonly float[] Cosines = BuildCosines();

    /// <summary>Builds the picture.</summary>
    /// <param name="frame">The frame with the coefficients of every component.</param>
    /// <param name="adobeTransform">The colour transform of the Adobe marker, or -1 without one.</param>
    /// <returns>The picture: gray for one component, RGB otherwise.</returns>
    public static PrintDecodedImage Assemble(PrintJpegFrame frame, int adobeTransform)
    {
        var (horizontalMax, verticalMax) = (frame.HorizontalMax, frame.VerticalMax);
        var planes = Array.ConvertAll(frame.Components, component => Plane(component, frame.Precision));
        var count = frame.Components.Length;
        var channels = count == 1 ? 1 : 3;
        var samples = new byte[frame.Width * frame.Height * channels];
        Span<byte> pixel = stackalloc byte[4];
        for (var y = 0; y < frame.Height; y++)
        {
            for (var x = 0; x < frame.Width; x++)
            {
                for (var index = 0; index < count; index++)
                {
                    var component = frame.Components[index];
                    var sampleX = x * component.Horizontal / horizontalMax;
                    var sampleY = y * component.Vertical / verticalMax;
                    pixel[index] = planes[index][(sampleY * component.BlocksPerRow * 8) + sampleX];
                }

                Convert(pixel[..count], adobeTransform, samples.AsSpan(((y * frame.Width) + x) * channels, channels));
            }
        }

        return new PrintDecodedImage(frame.Width, frame.Height, channels, IsJpeg: false, samples, ReadOnlyMemory<byte>.Empty);
    }

    private static void Convert(Span<byte> pixel, int adobeTransform, Span<byte> target)
    {
        if (pixel.Length == 1)
        {
            target[0] = pixel[0];
            return;
        }

        var luminanceChroma = pixel.Length == 3 ? adobeTransform != 0 : adobeTransform == 2;
        if (luminanceChroma)
        {
            Rgb(pixel);
        }

        if (pixel.Length == 3)
        {
            pixel.CopyTo(target);
            return;
        }

        // Adobe files store the inks inverted (255 is no ink); in a YCCK file the first three come out of the colour transform as cyan, magenta and
        // yellow ink, which have to be inverted once more.
        var inverted = adobeTransform >= 0;
        var black = inverted ? pixel[3] : 255 - pixel[3];
        for (var channel = 0; channel < 3; channel++)
        {
            var paper = adobeTransform == 0 ? pixel[channel] : 255 - pixel[channel];
            target[channel] = (byte)(((paper * black) + 127) / 255);
        }
    }

    private static void Rgb(Span<byte> pixel)
    {
        var y = (float)pixel[0];
        var cb = pixel[1] - 128f;
        var cr = pixel[2] - 128f;
        pixel[0] = Clamp(y + (1.402f * cr), byte.MaxValue);
        pixel[1] = Clamp(y - (0.344136f * cb) - (0.714136f * cr), byte.MaxValue);
        pixel[2] = Clamp(y + (1.772f * cb), byte.MaxValue);
    }

    private static byte Clamp(float value, int maximum) => (byte)Math.Clamp((int)MathF.Round(value, MidpointRounding.AwayFromZero), 0, maximum);

    private static byte[] Plane(PrintJpegComponent component, int precision)
    {
        var width = component.BlocksPerRow * 8;
        var plane = new byte[width * component.BlockRows * 8];
        var shift = 1 << (precision - 1);
        var maximum = (1 << precision) - 1;
        var block = new float[64];
        for (var row = 0; row < component.BlockRows; row++)
        {
            for (var column = 0; column < component.BlocksPerRow; column++)
            {
                Inverse(component.Coefficients.AsSpan(((row * component.BlocksPerRow) + column) * 64, 64), component.Quantization!, block);
                for (var index = 0; index < 64; index++)
                {
                    var sample = Math.Clamp((int)MathF.Round(block[index] + shift, MidpointRounding.AwayFromZero), 0, maximum);
                    plane[(((row * 8) + (index / 8)) * width) + (column * 8) + (index % 8)] = (byte)(sample >> (precision - 8));
                }
            }
        }

        return plane;
    }

    private static void Inverse(ReadOnlySpan<int> coefficients, int[] quantization, float[] output)
    {
        Span<float> temporary = stackalloc float[64];
        for (var row = 0; row < 8; row++)
        {
            for (var x = 0; x < 8; x++)
            {
                var sum = 0f;
                for (var u = 0; u < 8; u++)
                {
                    sum += Cosines[(x * 8) + u] * coefficients[(row * 8) + u] * quantization[(row * 8) + u];
                }

                temporary[(row * 8) + x] = sum;
            }
        }

        for (var column = 0; column < 8; column++)
        {
            for (var y = 0; y < 8; y++)
            {
                var sum = 0f;
                for (var v = 0; v < 8; v++)
                {
                    sum += Cosines[(y * 8) + v] * temporary[(v * 8) + column];
                }

                output[(y * 8) + column] = sum / 4f;
            }
        }
    }

    private static float[] BuildCosines()
    {
        var table = new float[64];
        for (var x = 0; x < 8; x++)
        {
            for (var u = 0; u < 8; u++)
            {
                var scale = u == 0 ? (float)(1d / Math.Sqrt(2d)) : 1f;
                table[(x * 8) + u] = scale * (float)Math.Cos(((2 * x) + 1) * u * Math.PI / 16d);
            }
        }

        return table;
    }
}
