<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\Enums;

use Modules\Platform\Localization\Domain\ValueObjects\Locale;

/**
 * The five locales a tenant can customise. `en-US` is the English dictionary of the engine (stored under `en`); the Swiss and
 * Italian variants are dictionaries of their own on top of their language.
 */
enum CustomizerLocale: string
{
    case ItCh = 'it-CH';
    case ItIt = 'it-IT';
    case DeCh = 'de-CH';
    case FrCh = 'fr-CH';
    case EnUs = 'en-US';

    /**
     * The locale of the dictionary builder that holds the system texts of this code.
     */
    public function dictionaryLocale(): Locale
    {
        return Locale::from($this === self::EnUs ? 'en' : $this->value);
    }

    /**
     * The code under which the texts of a dictionary locale are customised: de-CH is de-CH, en is en-US, a plain language none.
     */
    public static function fromDictionaryLocale(Locale $locale): ?self
    {
        return $locale->value() === 'en' ? self::EnUs : self::tryFromLoose($locale->value());
    }

    /**
     * Case-insensitive lookup accepting both separators; the neutral `en` is English (en-US).
     */
    public static function tryFromLoose(?string $value): ?self
    {
        if ($value === null) {
            return null;
        }

        $normalized = strtolower(str_replace('_', '-', trim($value)));

        if ($normalized === 'en') {
            return self::EnUs;
        }

        foreach (self::cases() as $case) {
            if (strtolower($case->value) === $normalized) {
                return $case;
            }
        }

        return null;
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $locale): string => $locale->value, self::cases());
    }
}
