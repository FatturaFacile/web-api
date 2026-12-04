<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Services;

/**
 * The 27 EU Member States (ISO 3166-1 alpha-2; Greece is GR, its VAT prefix is EL), the country scopes of the decision matrix and the quarter helpers.
 */
final class EuCountries
{
    /** @var list<string> */
    public const array MEMBERS = [
        'AT', 'BE', 'BG', 'HR', 'CY', 'CZ', 'DK', 'EE', 'FI', 'FR', 'DE', 'GR', 'HU', 'IE', 'IT', 'LV', 'LT', 'LU', 'MT', 'NL', 'PL', 'PT', 'RO', 'SK', 'SI', 'ES', 'SE',
    ];

    /** VAT identification prefix where it differs from the ISO code. */
    public const array VAT_PREFIX = ['GR' => 'EL'];

    public static function isMember(string $country): bool
    {
        return in_array(strtoupper($country), self::MEMBERS, true);
    }

    /**
     * Country scope test of the decision matrix. "*" any; "EU" a Member State (for the destination: one other than the seller's country, the
     * cross-border case); "NON_EU" a country outside the EU-27 and not Switzerland; otherwise the exact ISO code.
     */
    public static function matches(string $scope, string $country, ?string $sellerCountry = null): bool
    {
        $country = strtoupper($country);

        return match ($scope) {
            '*' => true,
            'EU' => self::isMember($country) && ($sellerCountry === null || $country !== strtoupper($sellerCountry)),
            'NON_EU' => ! self::isMember($country) && $country !== 'CH',
            default => strtoupper($scope) === $country,
        };
    }

    /**
     * @return array{year: int, quarter: int, start: string, end: string, label: string}
     */
    public static function quarter(string $label): array
    {
        if (preg_match('/^(\d{4})-Q([1-4])$/', $label, $parts) !== 1) {
            return ['year' => 0, 'quarter' => 0, 'start' => '', 'end' => '', 'label' => $label];
        }

        $year = (int) $parts[1];
        $quarter = (int) $parts[2];
        $startMonth = ($quarter - 1) * 3 + 1;
        $endMonth = $startMonth + 2;

        return [
            'year' => $year,
            'quarter' => $quarter,
            'start' => sprintf('%04d-%02d-01', $year, $startMonth),
            'end' => date('Y-m-t', (int) strtotime(sprintf('%04d-%02d-01', $year, $endMonth))),
            'label' => $label,
        ];
    }
}
