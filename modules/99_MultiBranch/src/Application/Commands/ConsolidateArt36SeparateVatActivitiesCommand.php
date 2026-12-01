<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Commands;

/**
 * Periodic VAT settlement of every separate activity (Art. 36 DPR 633/72) of a year, consolidated into the LIPE Quadro VP and the F24 payload.
 */
final readonly class ConsolidateArt36SeparateVatActivitiesCommand
{
    /**
     * @param  string  $periodType  monthly | quarterly
     * @param  int  $period  Month (1-12) or quarter (1-4)
     * @param  float  $openingCredit  Credit of the previous year that the company brings to the first period (VP9).
     */
    public function __construct(
        public int $year,
        public string $periodType,
        public int $period,
        public float $openingCredit = 0.0,
    ) {}
}
