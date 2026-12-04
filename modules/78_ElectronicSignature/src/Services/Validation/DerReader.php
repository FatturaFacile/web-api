<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Services\Validation;

/**
 * A minimal ASN.1 DER walker, enough to read the structures of CMS signatures and RFC 3161 time stamps (no general parser:
 * definite lengths only, which is all DER allows).
 */
final class DerReader
{
    /**
     * Reads one TLV at an offset.
     *
     * @return array{tag: int, header: int, length: int, start: int, end: int}|null null when the bytes do not hold a complete element
     */
    public static function read(string $der, int $offset = 0): ?array
    {
        $size = strlen($der);

        if ($offset + 2 > $size) {
            return null;
        }

        $tag = ord($der[$offset]);
        $first = ord($der[$offset + 1]);
        $header = 2;

        if ($first < 0x80) {
            $length = $first;
        } else {
            $count = $first & 0x7F;

            if ($count === 0 || $count > 4 || $offset + 2 + $count > $size) {
                return null;
            }

            $length = 0;

            for ($i = 0; $i < $count; $i++) {
                $length = ($length << 8) | ord($der[$offset + 2 + $i]);
            }

            $header += $count;
        }

        $start = $offset + $header;
        $end = $start + $length;

        return $end > $size ? null : ['tag' => $tag, 'header' => $header, 'length' => $length, 'start' => $start, 'end' => $end];
    }

    /**
     * The direct children of a constructed element.
     *
     * @param  array{tag: int, header: int, length: int, start: int, end: int}  $element
     * @return list<array{tag: int, header: int, length: int, start: int, end: int}>
     */
    public static function children(string $der, array $element): array
    {
        $children = [];
        $offset = $element['start'];

        while ($offset < $element['end']) {
            $child = self::read($der, $offset);

            if ($child === null) {
                break;
            }

            $children[] = $child;
            $offset = $child['end'];
        }

        return $children;
    }

    /**
     * The whole TLV (header included) of an element.
     *
     * @param  array{tag: int, header: int, length: int, start: int, end: int}  $element
     */
    public static function raw(string $der, array $element): string
    {
        return substr($der, $element['start'] - $element['header'], $element['header'] + $element['length']);
    }

    /**
     * The content bytes of an element.
     *
     * @param  array{tag: int, header: int, length: int, start: int, end: int}  $element
     */
    public static function content(string $der, array $element): string
    {
        return substr($der, $element['start'], $element['length']);
    }

    /**
     * The dotted form of an OBJECT IDENTIFIER element.
     *
     * @param  array{tag: int, header: int, length: int, start: int, end: int}  $element
     */
    public static function oid(string $der, array $element): string
    {
        $bytes = self::content($der, $element);

        if ($bytes === '') {
            return '';
        }

        $parts = [];
        $value = 0;
        $first = true;

        foreach (str_split($bytes) as $byte) {
            $value = ($value << 7) | (ord($byte) & 0x7F);

            if ((ord($byte) & 0x80) === 0) {
                if ($first) {
                    $arc = $value < 40 ? 0 : ($value < 80 ? 1 : 2);
                    $parts[] = $arc;
                    $parts[] = $value - 40 * $arc;
                    $first = false;
                } else {
                    $parts[] = $value;
                }

                $value = 0;
            }
        }

        return implode('.', $parts);
    }
}
