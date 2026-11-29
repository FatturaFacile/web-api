<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Support;

/**
 * Country, postal code and zone of the free-form shipping address of a sales order. The address is either a JSON object
 * (country, postal_code, zone keys) or text whose last token is the ISO country code and which contains a 4 or 5 digit
 * postal code.
 */
final class ShippingAddressParser
{
    /**
     * @return array{country: string|null, postal_code: string|null, zone: string|null}
     */
    public static function parse(?string $address): array
    {
        $empty = ['country' => null, 'postal_code' => null, 'zone' => null];

        if ($address === null || trim($address) === '') {
            return $empty;
        }

        $decoded = json_decode($address, true);

        if (is_array($decoded)) {
            $pick = static function (array $keys) use ($decoded): ?string {
                foreach ($keys as $key) {
                    if (isset($decoded[$key]) && is_scalar($decoded[$key]) && trim((string) $decoded[$key]) !== '') {
                        return trim((string) $decoded[$key]);
                    }
                }

                return null;
            };
            $country = $pick(['country_code', 'country', 'nation']);

            return [
                'country' => $country !== null ? strtoupper($country) : null,
                'postal_code' => $pick(['postal_code', 'postcode', 'zip', 'cap']),
                'zone' => $pick(['zone', 'shipping_zone']),
            ];
        }

        $country = preg_match('/\b([A-Za-z]{2})\s*$/u', trim($address), $country) === 1 ? strtoupper($country[1]) : null;
        $postal = preg_match('/\b(\d{4,5})\b/u', $address, $postal) === 1 ? $postal[1] : null;

        return ['country' => $country, 'postal_code' => $postal, 'zone' => null];
    }

    /**
     * Whether an address passes the destination criteria of a wave rule (empty criteria pass everything).
     *
     * @param  list<string>  $countries
     * @param  list<string>  $postalPrefixes
     */
    public static function matches(?string $address, array $countries, array $postalPrefixes, ?string $zone): bool
    {
        if ($countries === [] && $postalPrefixes === [] && ($zone === null || $zone === '')) {
            return true;
        }

        $parsed = self::parse($address);

        if ($countries !== [] && ! in_array($parsed['country'], array_map('strtoupper', $countries), true)) {
            return false;
        }

        if ($postalPrefixes !== []) {
            $postal = $parsed['postal_code'] ?? '';
            $hit = false;

            foreach ($postalPrefixes as $prefix) {
                if ($prefix !== '' && str_starts_with($postal, $prefix)) {
                    $hit = true;
                    break;
                }
            }

            if (! $hit) {
                return false;
            }
        }

        if ($zone !== null && $zone !== '') {
            $candidate = $parsed['zone'] ?? $parsed['country'];

            if ($candidate === null || strcasecmp($candidate, $zone) !== 0) {
                return false;
            }
        }

        return true;
    }
}
