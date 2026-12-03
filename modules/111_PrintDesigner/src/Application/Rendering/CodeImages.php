<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Rendering;

use Endroid\QrCode\QrCode;
use Endroid\QrCode\Writer\PngWriter;
use Picqer\Barcode\BarcodeGenerator;
use Picqer\Barcode\BarcodeGeneratorPNG;
use Throwable;

/**
 * Barcode and QR code images (PNG data URIs) for the PDF output.
 */
final class CodeImages
{
    /** Symbologies a barcode element supports. */
    public const array SYMBOLOGIES = ['code128', 'ean13', 'qr'];

    public function barcode(string $value, string $symbology): ?string
    {
        if ($value === '') {
            return null;
        }

        try {
            if ($symbology === 'qr') {
                return (new PngWriter)->write(new QrCode(data: $value, size: 400, margin: 0))->getDataUri();
            }

            $type = $symbology === 'ean13' ? BarcodeGenerator::TYPE_EAN_13 : BarcodeGenerator::TYPE_CODE_128;

            return 'data:image/png;base64,'.base64_encode((new BarcodeGeneratorPNG)->getBarcode($value, $type, 3, 60));
        } catch (Throwable) {
            return null;
        }
    }
}
