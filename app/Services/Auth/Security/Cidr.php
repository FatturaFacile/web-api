<?php

declare(strict_types=1);

namespace App\Services\Auth\Security;

/**
 * IPv4 and IPv6 CIDR arithmetic for the conditional access allow list. A bare address is a single host (/32 or /128).
 */
final class Cidr
{
    /**
     * Whether the text is an IPv4 or IPv6 address, or an address with a prefix length in range.
     */
    public static function isValid(string $cidr): bool
    {
        return self::parse($cidr) !== null;
    }

    /**
     * Whether the address lies inside the network. An invalid address or network never matches.
     */
    public static function contains(string $cidr, string $ip): bool
    {
        $network = self::parse($cidr);
        $address = self::pack($ip);

        if ($network === null || $address === null || strlen($network['bytes']) !== strlen($address)) {
            return false;
        }

        $fullBytes = intdiv($network['prefix'], 8);
        $remainder = $network['prefix'] % 8;

        if ($fullBytes > 0 && substr($network['bytes'], 0, $fullBytes) !== substr($address, 0, $fullBytes)) {
            return false;
        }

        if ($remainder === 0) {
            return true;
        }

        $mask = (0xFF << (8 - $remainder)) & 0xFF;

        return (ord($network['bytes'][$fullBytes]) & $mask) === (ord($address[$fullBytes]) & $mask);
    }

    /**
     * @return array{bytes: string, prefix: int}|null
     */
    private static function parse(string $cidr): ?array
    {
        $cidr = trim($cidr);
        $parts = explode('/', $cidr);

        if (count($parts) > 2) {
            return null;
        }

        $bytes = self::pack($parts[0]);

        if ($bytes === null) {
            return null;
        }

        $max = strlen($bytes) * 8;

        if (count($parts) === 1) {
            return ['bytes' => $bytes, 'prefix' => $max];
        }

        if ($parts[1] === '' || ! ctype_digit($parts[1]) || (int) $parts[1] > $max) {
            return null;
        }

        return ['bytes' => $bytes, 'prefix' => (int) $parts[1]];
    }

    private static function pack(string $ip): ?string
    {
        if (filter_var($ip, FILTER_VALIDATE_IP) === false) {
            return null;
        }

        $packed = inet_pton($ip);

        if ($packed === false) {
            return null;
        }

        // An IPv4-mapped IPv6 address (::ffff:203.0.113.5) is the IPv4 address behind it.
        if (strlen($packed) === 16 && str_starts_with($packed, str_repeat("\0", 10)."\xff\xff")) {
            return substr($packed, 12);
        }

        return $packed;
    }
}
