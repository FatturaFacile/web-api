<?php

declare(strict_types=1);

namespace Modules\Documents\Services;

use GdImage;

/**
 * Prepares a photo taken with the mobile app for storage and OCR: honours the EXIF orientation, applies the rotation,
 * deskew angle and perspective crop the app detected, optionally enhances the contrast, limits the size and re-encodes
 * the image, which drops every EXIF block (GPS position, device serial, thumbnails) for privacy. Formats GD cannot
 * decode (TIFF) are stored as they are and reported as not processed.
 */
final class ReceiptImagePreprocessor
{
    /**
     * @param  array{rotation?: int|null, deskew_angle?: float|int|null, corners?: list<array{x: float|int, y: float|int}>|null, auto_enhance?: bool|null, client_corrected?: bool|null}  $options
     * @return array{content: string, mime_type: string, extension: string, metadata: array<string, mixed>}
     */
    public function process(string $content, string $mimeType, array $options): array
    {
        $metadata = [
            'original_size' => strlen($content),
            'original_sha256' => hash('sha256', $content),
            'original_mime_type' => $mimeType,
            'rotation' => (int) ($options['rotation'] ?? 0),
            'deskew_angle' => (float) ($options['deskew_angle'] ?? 0),
            'perspective_corners' => $options['corners'] ?? null,
            'client_corrected' => (bool) ($options['client_corrected'] ?? false),
            'auto_enhance' => (bool) ($options['auto_enhance'] ?? false),
            'processed' => false,
            'exif_stripped' => false,
        ];

        $image = $this->decode($content, $mimeType);

        if ($image === null) {
            return ['content' => $content, 'mime_type' => $mimeType, 'extension' => $this->extension($mimeType), 'metadata' => $metadata];
        }

        $image = $this->orient($image, $content, $mimeType);

        if ($metadata['rotation'] !== 0) {
            $image = $this->rotate($image, -1 * $metadata['rotation']);
        }

        if ($metadata['deskew_angle'] !== 0.0 && ! $metadata['client_corrected']) {
            $image = $this->rotate($image, -1 * $metadata['deskew_angle']);
        }

        if (! $metadata['client_corrected'] && is_array($options['corners'] ?? null) && count($options['corners']) === 4) {
            $image = $this->cropToQuadrilateral($image, $options['corners']);
        }

        $image = $this->limit($image);

        if ($metadata['auto_enhance']) {
            imagefilter($image, IMG_FILTER_GRAYSCALE);
            imagefilter($image, IMG_FILTER_CONTRAST, -25);
            imagefilter($image, IMG_FILTER_BRIGHTNESS, 8);
        }

        $keepPng = $mimeType === 'image/png';
        $output = $this->encode($image, $keepPng ? 'image/png' : 'image/jpeg');
        $metadata['processed'] = true;
        $metadata['exif_stripped'] = true;
        $metadata['width'] = imagesx($image);
        $metadata['height'] = imagesy($image);

        return ['content' => $output, 'mime_type' => $keepPng ? 'image/png' : 'image/jpeg', 'extension' => $keepPng ? 'png' : 'jpg', 'metadata' => $metadata];
    }

    private function decode(string $content, string $mimeType): ?GdImage
    {
        if (! function_exists('imagecreatefromstring') || ! in_array($mimeType, ['image/jpeg', 'image/png', 'image/webp'], true)) {
            return null;
        }

        $image = @imagecreatefromstring($content);

        return $image === false ? null : $image;
    }

    /**
     * Applies the orientation the camera recorded in EXIF before the metadata is dropped.
     */
    private function orient(GdImage $image, string $content, string $mimeType): GdImage
    {
        if ($mimeType !== 'image/jpeg' || ! function_exists('exif_read_data')) {
            return $image;
        }

        $stream = fopen('php://temp', 'r+b');

        if ($stream === false) {
            return $image;
        }

        fwrite($stream, $content);
        rewind($stream);
        $exif = @exif_read_data($stream);
        fclose($stream);

        return match ((int) ($exif['Orientation'] ?? 1)) {
            3 => $this->rotate($image, 180),
            6 => $this->rotate($image, -90),
            8 => $this->rotate($image, 90),
            default => $image,
        };
    }

    private function rotate(GdImage $image, float|int $degrees): GdImage
    {
        $white = (int) imagecolorallocate($image, 255, 255, 255);
        $rotated = imagerotate($image, (float) $degrees, $white);

        return $rotated === false ? $image : $rotated;
    }

    /**
     * Crops to the bounding box of the corners (normalised 0-1 or in pixels) the app detected for the receipt.
     *
     * @param  list<array{x: float|int, y: float|int}>  $corners
     */
    private function cropToQuadrilateral(GdImage $image, array $corners): GdImage
    {
        $width = imagesx($image);
        $height = imagesy($image);
        $normalised = max(array_map(static fn (array $corner): float => max((float) $corner['x'], (float) $corner['y']), $corners)) <= 1.0;
        $xs = array_map(static fn (array $corner): float => (float) $corner['x'] * ($normalised ? $width : 1), $corners);
        $ys = array_map(static fn (array $corner): float => (float) $corner['y'] * ($normalised ? $height : 1), $corners);
        $x = (int) max(0, floor(min($xs)));
        $y = (int) max(0, floor(min($ys)));
        $cropWidth = (int) min($width - $x, ceil(max($xs)) - $x);
        $cropHeight = (int) min($height - $y, ceil(max($ys)) - $y);

        if ($cropWidth < 50 || $cropHeight < 50) {
            return $image;
        }

        $cropped = imagecrop($image, ['x' => $x, 'y' => $y, 'width' => $cropWidth, 'height' => $cropHeight]);

        return $cropped === false ? $image : $cropped;
    }

    private function limit(GdImage $image): GdImage
    {
        $max = (int) config('dms.capture.max_dimension', 3000);
        $width = imagesx($image);
        $height = imagesy($image);

        if (max($width, $height) <= $max) {
            return $image;
        }

        $scaled = imagescale($image, $width >= $height ? $max : (int) round($width * $max / $height), $height > $width ? $max : -1);

        return $scaled === false ? $image : $scaled;
    }

    private function encode(GdImage $image, string $mimeType): string
    {
        ob_start();

        if ($mimeType === 'image/png') {
            imagepng($image, null, 6);
        } else {
            imagejpeg($image, null, 85);
        }

        return (string) ob_get_clean();
    }

    private function extension(string $mimeType): string
    {
        return match ($mimeType) {
            'image/png' => 'png',
            'image/webp' => 'webp',
            'image/tiff' => 'tiff',
            default => 'jpg',
        };
    }
}
