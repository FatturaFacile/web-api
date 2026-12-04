<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Domain\Enums;

/**
 * Locales of the voice surfaces. The Italian text serves it-IT and it-CH, the German text de-CH and the French text fr-CH; the currency follows the
 * country of the locale (CHF for the Swiss ones, EUR otherwise).
 */
enum VoiceLocale: string
{
    case ItalianItaly = 'it-IT';
    case ItalianSwitzerland = 'it-CH';
    case GermanSwitzerland = 'de-CH';
    case FrenchSwitzerland = 'fr-CH';
    case EnglishUnitedStates = 'en-US';

    public function language(): string
    {
        return substr($this->value, 0, 2);
    }

    public function defaultCurrency(): string
    {
        return match ($this) {
            self::ItalianItaly, self::EnglishUnitedStates => 'EUR',
            self::ItalianSwitzerland, self::GermanSwitzerland, self::FrenchSwitzerland => 'CHF',
        };
    }

    /**
     * BCP-47 tag handed to a text to speech engine or to the browser speech synthesis.
     */
    public function speechTag(): string
    {
        return $this->value;
    }

    /**
     * Tolerant parsing of what a platform sends: "de-DE", "de_CH", "it", "en-GB" all resolve to the closest supported locale.
     */
    public static function fromPlatformTag(?string $tag): self
    {
        $normalised = str_replace('_', '-', trim((string) $tag));

        if (($exact = self::tryFrom($normalised)) !== null) {
            return $exact;
        }

        return match (strtolower(substr($normalised, 0, 2))) {
            'de' => self::GermanSwitzerland,
            'fr' => self::FrenchSwitzerland,
            'it' => str_ends_with(strtoupper($normalised), '-CH') ? self::ItalianSwitzerland : self::ItalianItaly,
            default => self::EnglishUnitedStates,
        };
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $locale): string => $locale->value, self::cases());
    }
}
