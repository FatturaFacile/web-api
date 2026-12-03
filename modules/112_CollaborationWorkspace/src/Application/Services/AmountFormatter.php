<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

/**
 * Amounts as the reader of the locale expects them: 1'250.00 CHF in the Swiss locales, 1.250,00 EUR in Italian, German and French outside Switzerland.
 */
final class AmountFormatter
{
    public function format(float|int|string|null $amount, ?string $currency, string $locale): string
    {
        if (! is_numeric($amount)) {
            return '';
        }

        $currency = strtoupper((string) ($currency ?: 'CHF'));
        $swiss = str_ends_with(strtoupper($locale), '-CH') || $currency === 'CHF';
        $language = strtolower(substr($locale, 0, 2));

        if ($swiss) {
            $number = number_format((float) $amount, 2, '.', "'");
        } elseif ($language === 'en') {
            $number = number_format((float) $amount, 2, '.', ',');
        } else {
            $number = number_format((float) $amount, 2, ',', '.');
        }

        return $currency === 'EUR' && $language !== 'en' && ! $swiss ? $number.' €' : $currency.' '.$number;
    }
}
