<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Services;

/**
 * Swiss cash rounding to 5 Rappen (CHF 0.05). Only the cash a customer hands over is rounded; cards, TWINT and every other electronic amount stay
 * exact to CHF 0.01. The arithmetic runs on whole Rappen so that .02 rounds down and .03 rounds up, with no floating point.
 */
final class SwissCashRounding
{
    public const string Step = '0.05';

    /**
     * @return string the amount rounded to the nearest 5 Rappen, two decimals
     */
    public function round(string $amount): string
    {
        $rappen = (int) bcmul(bcround($amount, 2), '100', 0);
        $rounded = $rappen >= 0 ? intdiv($rappen + 2, 5) * 5 : -(intdiv(-$rappen + 2, 5) * 5);

        return bcdiv((string) $rounded, '100', 2);
    }

    /**
     * @return string rounded minus exact, for instance `0.02` for 12.33 and `-0.02` for 12.32
     */
    public function delta(string $amount): string
    {
        return bcsub($this->round($amount), bcround($amount, 2), 2);
    }
}
