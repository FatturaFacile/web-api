<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Domain\Support;

/**
 * The proof of presence of a pick-by-voice operator. The system reads out a location and the operator answers with the check digits that are printed
 * on the label of that location: the last digits of its barcode (or of its code), or, when the code has no digits, a checksum of its characters.
 * The item is confirmed with the last characters of its barcode.
 */
final class PickCheckDigit
{
    public static function forLocation(?string $barcode, ?string $code, int $length = 2): string
    {
        foreach ([$barcode, $code] as $source) {
            $digits = preg_replace('/\D+/', '', (string) $source) ?? '';

            if (strlen($digits) >= $length) {
                return substr($digits, -$length);
            }
        }

        return self::checksum((string) ($barcode ?: $code), $length);
    }

    /**
     * Sum of the digits and of the alphabet positions of the letters, modulo 10^length, zero padded.
     */
    public static function checksum(string $value, int $length = 2): string
    {
        $sum = 0;

        foreach (str_split(strtoupper($value)) as $char) {
            if (ctype_digit($char)) {
                $sum += (int) $char;
            } elseif (ctype_alpha($char)) {
                $sum += ord($char) - 64;
            }
        }

        return str_pad((string) ($sum % (10 ** $length)), $length, '0', STR_PAD_LEFT);
    }

    public static function itemSuffix(?string $barcode, ?string $sku, int $length = 4): string
    {
        $source = trim((string) ($barcode !== null && $barcode !== '' ? $barcode : $sku));

        return strtoupper(mb_substr($source, -$length));
    }

    /**
     * What the operator said, reduced to the characters that count: "4 2", "forty-two" is not understood, "42." becomes "42".
     */
    public static function normalise(?string $spoken): string
    {
        return strtoupper(preg_replace('/[^0-9A-Za-z]+/', '', (string) $spoken) ?? '');
    }

    public static function matches(?string $spoken, string $expected): bool
    {
        $said = self::normalise($spoken);

        return $said !== '' && hash_equals(self::normalise($expected), $said);
    }
}
