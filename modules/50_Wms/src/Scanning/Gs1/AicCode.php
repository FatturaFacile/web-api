<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Gs1;

use Modules\Wms\Picking\Support\Gs1;

/**
 * The Italian pharmaceutical code (Codice AIC, "bollino"): nine digits, the ninth is the check character of the Ministero della
 * Salute (modulus 10 over the first eight digits, the digit next to the check weighted 2, the one before it 1, and so on; the
 * digits of a two-digit product are added up). It travels in three forms, all read to the same nine digits:
 *
 *  - Code 39 with the letter "A" in front ("A012745136"), the printed bollino;
 *  - EAN-13 "380" + AIC + GS1 check digit, the retail barcode of the pack;
 *  - GTIN-14 "0380" + AIC + GS1 check digit, the key (AI 01) of the GS1 DataMatrix that carries lot, expiry and serial.
 *
 * Pure functions: no database, no framework.
 */
final class AicCode
{
    public const int LENGTH = 9;

    /**
     * The check character of the first eight digits.
     */
    public static function checkDigit(string $firstEight): int
    {
        $sum = 0;
        $weight = 2;

        for ($index = strlen($firstEight) - 1; $index >= 0; $index--) {
            $product = (int) $firstEight[$index] * $weight;
            $sum += intdiv($product, 10) + $product % 10;
            $weight = $weight === 2 ? 1 : 2;
        }

        return (10 - $sum % 10) % 10;
    }

    /**
     * Whether the text is nine digits whose last one is the right check character.
     */
    public static function isValid(string $aic): bool
    {
        return preg_match('/^\d{9}$/', $aic) === 1 && self::checkDigit(substr($aic, 0, 8)) === (int) $aic[8];
    }

    /**
     * The nine digits of a Code 39 pharmaceutical code ("A" + nine digits), or null for any other text. The check character is
     * not verified here.
     */
    public static function fromCode39(string $text): ?string
    {
        return preg_match('/^A(\d{9})$/', $text, $match) === 1 ? $match[1] : null;
    }

    /**
     * The AIC inside a GTIN-13 ("380" + AIC + check) or GTIN-14 ("0380" + AIC + check), or null when the GTIN is not a
     * pharmaceutical one, its GS1 check digit is wrong or the AIC check character is wrong.
     */
    public static function fromGtin(string $gtin): ?string
    {
        if (preg_match('/^\d{13,14}$/', $gtin) !== 1 || Gs1::checkDigit(substr($gtin, 0, -1)) !== (int) substr($gtin, -1)) {
            return null;
        }

        $ean = strlen($gtin) === 14 ? (str_starts_with($gtin, '0') ? substr($gtin, 1) : null) : $gtin;

        if ($ean === null || ! str_starts_with($ean, Gs1Catalog::PHARMA_GTIN_PREFIX)) {
            return null;
        }

        $aic = substr($ean, 3, self::LENGTH);

        return self::isValid($aic) ? $aic : null;
    }

    /**
     * EAN-13 of an AIC ("380" + AIC + GS1 check digit).
     */
    public static function toGtin13(string $aic): string
    {
        $body = Gs1Catalog::PHARMA_GTIN_PREFIX.$aic;

        return $body.Gs1::checkDigit($body);
    }

    /**
     * GTIN-14 of an AIC ("0380" + AIC + GS1 check digit): the key of the GS1 DataMatrix of the pack.
     */
    public static function toGtin14(string $aic): string
    {
        return '0'.self::toGtin13($aic);
    }

    /**
     * The codes an item may be stored under for an AIC: the nine digits, the Code 39 form and both GTINs.
     *
     * @return list<string>
     */
    public static function variants(string $aic): array
    {
        return [$aic, 'A'.$aic, self::toGtin13($aic), self::toGtin14($aic)];
    }
}
