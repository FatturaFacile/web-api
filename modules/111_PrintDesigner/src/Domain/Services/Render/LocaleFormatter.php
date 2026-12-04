<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services\Render;

use DateTimeImmutable;
use Throwable;

/**
 * Formats numbers, dates and currencies the way the recipient reads them, never the way the operator's interface does.
 *
 * Swiss recipients (country CH): `CHF 1'250.50`, `31.12.2026`. Italian and other EU recipients: `€ 1.250,50`, `31/12/2026`; German `1.250,50 €`
 * and `31.12.2026`; French `1 250,50 €` (no-break space) and `31/12/2026`; English `€1,250.50` and `31/12/2026`.
 */
final class LocaleFormatter
{
    private const array SYMBOLS = ['EUR' => '€', 'USD' => '$', 'GBP' => '£'];

    /** Profile name: `ch` for a Swiss recipient, otherwise the document language. */
    private readonly string $profile;

    public function __construct(public readonly string $language, ?string $country = null)
    {
        $this->profile = strtoupper((string) $country) === 'CH' ? 'ch' : (in_array($language, ['it', 'de', 'fr', 'en'], true) ? $language : 'it');
    }

    public function profile(): string
    {
        return $this->profile;
    }

    public function number(float|int|string|null $value, int $decimals = 2): string
    {
        if ($value === null || $value === '' || ! is_numeric($value)) {
            return '';
        }

        [$thousands, $decimal] = match ($this->profile) {
            'ch', 'en' => $this->profile === 'ch' ? ["'", '.'] : [',', '.'],
            'fr' => ["\u{00A0}", ','],
            default => ['.', ','],
        };

        return number_format((float) $value, $decimals, $decimal, $thousands);
    }

    public function currency(float|int|string|null $value, string $currency = 'EUR', int $decimals = 2): string
    {
        $amount = $this->number($value, $decimals);

        if ($amount === '') {
            return '';
        }

        $currency = strtoupper($currency);

        return match ($this->profile) {
            'ch' => $currency.' '.$amount,
            'de' => $amount.' '.(self::SYMBOLS[$currency] ?? $currency),
            'fr' => $amount."\u{00A0}".(self::SYMBOLS[$currency] ?? $currency),
            'en' => (self::SYMBOLS[$currency] ?? $currency.' ').$amount,
            default => (self::SYMBOLS[$currency] ?? $currency).' '.$amount,
        };
    }

    public function date(DateTimeImmutable|string|null $value, bool $withTime = false): string
    {
        if ($value === null || $value === '') {
            return '';
        }

        try {
            $date = $value instanceof DateTimeImmutable ? $value : new DateTimeImmutable($value);
        } catch (Throwable) {
            return (string) $value;
        }

        $format = match ($this->profile) {
            'ch', 'de' => 'd.m.Y',
            default => 'd/m/Y',
        };

        return $date->format($withTime ? $format.' H:i' : $format);
    }

    /**
     * The three formats of the recipient, shown by the preview.
     *
     * @return array{currency: string, date: string, number: string}
     */
    public function samples(string $currency = 'CHF'): array
    {
        return [
            'currency' => $this->currency(1250.5, $currency),
            'date' => $this->date('2026-12-31'),
            'number' => $this->number(1250.5),
        ];
    }

    /**
     * Formats a value with the rule of a field or element: `currency`, `date`, `datetime`, `number`, `text`.
     *
     * @param  array<string, mixed>  $format
     */
    public function apply(mixed $value, array $format, string $currency): string
    {
        $type = (string) ($format['type'] ?? 'text');
        $decimals = isset($format['decimals']) && is_numeric($format['decimals']) ? max(0, min(6, (int) $format['decimals'])) : 2;

        return match ($type) {
            'currency' => $this->currency(is_scalar($value) ? $value : null, $currency, $decimals),
            'number' => $this->number(is_scalar($value) ? $value : null, isset($format['decimals']) ? $decimals : ($this->isWhole($value) ? 0 : 2)),
            'date' => $this->date(is_string($value) ? $value : null),
            'datetime' => $this->date(is_string($value) ? $value : null, true),
            'boolean' => $value ? 'X' : '',
            default => is_scalar($value) ? (string) $value : '',
        };
    }

    private function isWhole(mixed $value): bool
    {
        return is_numeric($value) && (float) $value === floor((float) $value);
    }
}
