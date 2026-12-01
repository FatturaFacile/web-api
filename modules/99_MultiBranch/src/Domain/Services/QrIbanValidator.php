<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Services;

/**
 * QR-IBAN of the Swiss QR-bill: a CH / LI IBAN of 21 characters whose institution identification (QR-IID, positions 5-9) lies in 30000 - 31999.
 */
final class QrIbanValidator
{
    public static function normalize(string $iban): string
    {
        return strtoupper((string) preg_replace('/\s+/', '', $iban));
    }

    public static function isIban(string $iban): bool
    {
        $iban = self::normalize($iban);

        if (preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{11,30}$/', $iban) !== 1) {
            return false;
        }

        $rearranged = substr($iban, 4).substr($iban, 0, 4);
        $digits = '';

        foreach (str_split($rearranged) as $character) {
            $digits .= ctype_alpha($character) ? (string) (ord($character) - 55) : $character;
        }

        $remainder = 0;

        foreach (str_split($digits, 7) as $chunk) {
            $remainder = (int) ($remainder.$chunk) % 97;
        }

        return $remainder === 1;
    }

    public static function isQrIban(string $iban): bool
    {
        $iban = self::normalize($iban);

        if (strlen($iban) !== 21 || ! in_array(substr($iban, 0, 2), ['CH', 'LI'], true) || ! self::isIban($iban)) {
            return false;
        }

        $iid = (int) substr($iban, 4, 5);

        return $iid >= 30000 && $iid <= 31999;
    }
}
