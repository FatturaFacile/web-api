<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Services;

/**
 * Language of a printed document: the one of the recipient's master record (customer or supplier), then the one the document stores, then the default of
 * the recipient's country. The language of the logged-in operator is never consulted.
 */
final class RecipientLocale
{
    public const array SUPPORTED = ['it', 'de', 'fr', 'en'];

    public static function resolve(?string $contactLanguage, ?string $documentLocale, ?string $country, string $fallback = 'it'): string
    {
        foreach ([$contactLanguage, $documentLocale] as $candidate) {
            $normalised = self::normalise($candidate);

            if ($normalised !== null) {
                return $normalised;
            }
        }

        return match (strtoupper((string) $country)) {
            'IT', 'SM', 'VA' => 'it',
            'DE', 'AT', 'LI' => 'de',
            'FR', 'MC', 'BE', 'LU' => 'fr',
            'GB', 'IE', 'US' => 'en',
            default => in_array($fallback, self::SUPPORTED, true) ? $fallback : 'it',
        };
    }

    /** `de-CH`, `DE_ch` or `de` become `de`; an unsupported language becomes null. */
    public static function normalise(?string $language): ?string
    {
        if ($language === null || trim($language) === '') {
            return null;
        }

        $short = strtolower(substr(trim($language), 0, 2));

        return in_array($short, self::SUPPORTED, true) ? $short : null;
    }
}
