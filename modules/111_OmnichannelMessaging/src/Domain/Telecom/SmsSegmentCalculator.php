<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Telecom;

/**
 * Splits a text into SMS segments the way the networks do: 160 characters in the GSM 7-bit alphabet (153 per part once concatenated, extension
 * characters such as € and { count twice), 70 characters in UCS-2 (67 per part) as soon as one character is outside GSM.
 */
final class SmsSegmentCalculator
{
    private const string GSM_BASIC = "@£\$¥èéùìòÇ\nØø\rÅåΔ_ΦΓΛΩΠΨΣΘΞÆæßÉ !\"#¤%&'()*+,-./0123456789:;<=>?¡ABCDEFGHIJKLMNOPQRSTUVWXYZÄÖÑÜ§¿abcdefghijklmnopqrstuvwxyzäöñüà";

    private const string GSM_EXTENSION = "^{}\\[~]|€\f";

    public function isGsm(string $text): bool
    {
        foreach (mb_str_split($text) as $char) {
            if (! str_contains(self::GSM_BASIC, $char) && ! str_contains(self::GSM_EXTENSION, $char)) {
                return false;
            }
        }

        return true;
    }

    /**
     * Length in the units of the encoding (extension characters are two septets in GSM).
     */
    public function length(string $text): int
    {
        if (! $this->isGsm($text)) {
            return intdiv(strlen(mb_convert_encoding($text, 'UTF-16LE', 'UTF-8')), 2);
        }

        $length = 0;

        foreach (mb_str_split($text) as $char) {
            $length += str_contains(self::GSM_EXTENSION, $char) ? 2 : 1;
        }

        return $length;
    }

    public function segments(string $text): int
    {
        $length = $this->length($text);

        if ($length === 0) {
            return 0;
        }

        [$single, $part] = $this->isGsm($text) ? [160, 153] : [70, 67];

        return $length <= $single ? 1 : (int) ceil($length / $part);
    }
}
