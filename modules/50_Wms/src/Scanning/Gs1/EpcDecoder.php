<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Gs1;

use Modules\Wms\Picking\Support\Gs1;

/**
 * Decodes the identifiers a UHF RFID tag carries: the 96-bit EPC in hexadecimal (SGTIN-96 and SSCC-96 are turned into a GTIN-14
 * with its serial and an SSCC-18) and the EPC pure identity / tag URIs (urn:epc:id:sgtin:..., urn:epc:tag:sgtin-96:...).
 */
final class EpcDecoder
{
    private const int HEADER_SGTIN96 = 0x30;

    private const int HEADER_SSCC96 = 0x31;

    /** Partition table: company prefix bits and digits; SGTIN item reference, SSCC serial reference bits and digits. */
    private const array SGTIN_PARTITIONS = [
        0 => [40, 12, 4, 1], 1 => [37, 11, 7, 2], 2 => [34, 10, 10, 3], 3 => [30, 9, 14, 4], 4 => [27, 8, 17, 5], 5 => [24, 7, 20, 6], 6 => [20, 6, 24, 7],
    ];

    private const array SSCC_PARTITIONS = [
        0 => [40, 12, 18, 5], 1 => [37, 11, 21, 6], 2 => [34, 10, 24, 7], 3 => [30, 9, 28, 8], 4 => [27, 8, 31, 9], 5 => [24, 7, 34, 10], 6 => [20, 6, 38, 11],
    ];

    public function looksLikeEpc(string $text): bool
    {
        return str_starts_with(strtolower($text), 'urn:epc:') || $this->looksLikeHexEpc($text);
    }

    /**
     * 96-bit EPC in hex (24 characters) of a scheme the warehouse reads.
     */
    public function looksLikeHexEpc(string $text): bool
    {
        return preg_match('/^[0-9A-Fa-f]{24}$/', $text) === 1 && in_array(hexdec(substr($text, 0, 2)), [self::HEADER_SGTIN96, self::HEADER_SSCC96], true);
    }

    /**
     * @return array{scheme: string, gtin?: string, sscc?: string, serial?: string, filter: ?int, uri: string}|null
     */
    public function decode(string $text): ?array
    {
        $text = trim($text);

        if (str_starts_with(strtolower($text), 'urn:epc:')) {
            return $this->decodeUri($text);
        }

        return $this->looksLikeHexEpc($text) ? $this->decodeHex($text) : null;
    }

    /**
     * @return array{scheme: string, gtin?: string, sscc?: string, serial?: string, filter: ?int, uri: string}|null
     */
    private function decodeHex(string $hex): ?array
    {
        $bits = '';

        foreach (str_split(strtoupper($hex)) as $character) {
            $bits .= str_pad(decbin((int) hexdec($character)), 4, '0', STR_PAD_LEFT);
        }

        $header = (int) bindec(substr($bits, 0, 8));
        $filter = (int) bindec(substr($bits, 8, 3));
        $partition = (int) bindec(substr($bits, 11, 3));

        if ($header === self::HEADER_SGTIN96) {
            [$prefixBits, $prefixDigits, $itemBits, $itemDigits] = self::SGTIN_PARTITIONS[$partition] ?? [0, 0, 0, 0];

            if ($prefixBits === 0) {
                return null;
            }

            $prefix = str_pad((string) bindec(substr($bits, 14, $prefixBits)), $prefixDigits, '0', STR_PAD_LEFT);
            $item = str_pad((string) bindec(substr($bits, 14 + $prefixBits, $itemBits)), $itemDigits, '0', STR_PAD_LEFT);
            $serial = (string) bindec(substr($bits, 14 + $prefixBits + $itemBits, 38));

            return ['scheme' => 'sgtin-96', 'gtin' => $this->gtin14($prefix, $item), 'serial' => $serial, 'filter' => $filter, 'uri' => "urn:epc:id:sgtin:{$prefix}.{$item}.{$serial}"];
        }

        [$prefixBits, $prefixDigits, $serialBits, $serialDigits] = self::SSCC_PARTITIONS[$partition] ?? [0, 0, 0, 0];

        if ($prefixBits === 0) {
            return null;
        }

        $prefix = str_pad((string) bindec(substr($bits, 14, $prefixBits)), $prefixDigits, '0', STR_PAD_LEFT);
        $reference = str_pad((string) bindec(substr($bits, 14 + $prefixBits, $serialBits)), $serialDigits, '0', STR_PAD_LEFT);

        return ['scheme' => 'sscc-96', 'sscc' => $this->sscc18($prefix, $reference), 'filter' => $filter, 'uri' => "urn:epc:id:sscc:{$prefix}.{$reference}"];
    }

    /**
     * @return array{scheme: string, gtin?: string, sscc?: string, serial?: string, filter: ?int, uri: string}|null
     */
    private function decodeUri(string $uri): ?array
    {
        $parts = explode(':', strtolower($uri));
        $scheme = $parts[3] ?? '';
        $fields = explode('.', $parts[4] ?? '');

        if (in_array($scheme, ['sgtin', 'sgtin-96'], true)) {
            $filter = null;

            if ($scheme === 'sgtin-96' && count($fields) === 4) {
                $filter = (int) array_shift($fields);
            }

            if (count($fields) !== 3 || ! ctype_digit($fields[0].$fields[1])) {
                return null;
            }

            return ['scheme' => 'sgtin-96', 'gtin' => $this->gtin14($fields[0], $fields[1]), 'serial' => $fields[2], 'filter' => $filter, 'uri' => $uri];
        }

        if (in_array($scheme, ['sscc', 'sscc-96'], true)) {
            $filter = null;

            if ($scheme === 'sscc-96' && count($fields) === 3) {
                $filter = (int) array_shift($fields);
            }

            if (count($fields) !== 2 || ! ctype_digit($fields[0].$fields[1])) {
                return null;
            }

            return ['scheme' => 'sscc-96', 'sscc' => $this->sscc18($fields[0], $fields[1]), 'filter' => $filter, 'uri' => $uri];
        }

        return null;
    }

    /**
     * Indicator digit (first digit of the item reference) + company prefix + rest of the item reference + check digit.
     */
    private function gtin14(string $prefix, string $itemReference): string
    {
        $body = $itemReference[0].$prefix.substr($itemReference, 1);

        return $body.Gs1::checkDigit($body);
    }

    /**
     * Extension digit (first digit of the serial reference) + company prefix + rest of the serial reference + check digit.
     */
    private function sscc18(string $prefix, string $serialReference): string
    {
        $body = $serialReference[0].$prefix.substr($serialReference, 1);

        return $body.Gs1::checkDigit($body);
    }
}
