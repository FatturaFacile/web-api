<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Services;

use NumberFormatter;

/**
 * The amount in words of the printed bill: the whole part spelled out in the language of the form, the cents as "NN/100" (the form of the
 * Italian cambiale: "milleduecento/50").
 */
final class AmountInWords
{
    private const array LOCALES = ['it' => 'it_IT', 'en' => 'en_GB', 'de' => 'de_CH', 'fr' => 'fr_CH'];

    public static function of(string $amount, string $language = 'it'): string
    {
        $amount = Money::halfUp($amount);
        [$whole, $cents] = explode('.', $amount) + [1 => '00'];
        $formatter = new NumberFormatter(self::LOCALES[$language] ?? 'it_IT', NumberFormatter::SPELLOUT);
        $words = $formatter->format((int) $whole);

        return ($words === false ? $whole : $words).'/'.$cents;
    }
}
