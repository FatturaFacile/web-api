<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Support;

use Picqer\Barcode\BarcodeGenerator;
use Picqer\Barcode\BarcodeGeneratorSVG;

/**
 * GS1-128 barcode of an SSCC: Code 128 starting with the FNC1 character, then the application identifier 00 and the 18
 * digits of the SSCC. The human readable line shows the application identifier in brackets.
 */
final class Gs1128Barcode
{
    public const string ApplicationIdentifier = '00';

    private const string Fnc1 = "\xF1";

    /**
     * The string handed to the Code 128 encoder: FNC1, AI 00, SSCC. The encoder picks the subset C for the digits.
     */
    public static function payload(string $sscc): string
    {
        $code = Sscc::normalize($sscc);

        if (! Sscc::isValid($code)) {
            throw new \InvalidArgumentException('The SSCC is not a valid 18 digit code.');
        }

        return self::Fnc1.self::ApplicationIdentifier.$code;
    }

    /**
     * Human readable interpretation, as printed under the symbol: (00) 3 1234567 123456789 1.
     */
    public static function humanReadable(string $sscc): string
    {
        $code = Sscc::normalize($sscc);

        return sprintf('(%s) %s %s %s %s', self::ApplicationIdentifier, substr($code, 0, 1), substr($code, 1, 7), substr($code, 8, 9), substr($code, 17, 1));
    }

    /**
     * The SVG of the symbol.
     */
    public static function svg(string $sscc, int $widthFactor = 2, int $height = 70): string
    {
        return (new BarcodeGeneratorSVG)->getBarcode(self::payload($sscc), BarcodeGenerator::TYPE_CODE_128, $widthFactor, $height);
    }

    /**
     * The symbol as a data URI an HTML image can show (used by the PDF renderer).
     */
    public static function dataUri(string $sscc, int $widthFactor = 2, int $height = 70): string
    {
        return 'data:image/svg+xml;base64,'.base64_encode(self::svg($sscc, $widthFactor, $height));
    }
}
