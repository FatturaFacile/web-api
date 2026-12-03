<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * Framework the group statements follow: OIC 17 / D.Lgs. 127/1991 (Italy), Swiss GAAP FER 30 / art. 963-963b CO (Switzerland), IFRS 10 (IAS 21, IAS 12, IFRS 3).
 */
enum AccountingStandard: string
{
    use ListsValues;

    case Oic17 = 'oic_17';
    case SwissGaapFer30 = 'swiss_gaap_fer_30';
    case Ifrs10 = 'ifrs_10';

    /**
     * IFRS 3 forbids the systematic amortization of goodwill: it is tested for impairment only.
     */
    public function allowsGoodwillAmortization(): bool
    {
        return $this !== self::Ifrs10;
    }

    public function defaultGoodwillYears(): int
    {
        return 5;
    }
}
