<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Support;

/**
 * A value that is shown one way and spoken another: an amount reads "CHF 1'234.50" on a screen and "1234 francs and 50" in SSML.
 */
final readonly class SpokenValue
{
    public const string KIND_MONEY = 'money';

    public const string KIND_NUMBER = 'number';

    public const string KIND_DIGITS = 'digits';

    public const string KIND_TIME = 'time';

    public function __construct(public string $kind, public float|int|string $value, public ?string $currency = null) {}

    public static function money(float|int $amount, string $currency): self
    {
        return new self(self::KIND_MONEY, $amount, strtoupper($currency));
    }

    public static function number(float|int $value): self
    {
        return new self(self::KIND_NUMBER, $value);
    }

    /**
     * Digits that are read one by one (a location, a check digit, an item suffix).
     */
    public static function digits(string $value): self
    {
        return new self(self::KIND_DIGITS, $value);
    }

    /**
     * Elapsed time in minutes, spoken as hours and minutes by the renderer.
     */
    public static function minutes(int $minutes): self
    {
        return new self(self::KIND_TIME, $minutes);
    }
}
