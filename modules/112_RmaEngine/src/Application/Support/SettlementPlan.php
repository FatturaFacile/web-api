<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Support;

/**
 * The computed settlement of a return: the refund of every line net of the restocking fee, the totals, the fiscal advice and the proportional
 * clawbacks of commissions and loyalty points. The same plan is previewed in the workbench and executed by the settlement.
 */
final readonly class SettlementPlan
{
    /**
     * @param  list<array<string, mixed>>  $lines
     * @param  array<string, string>  $totals
     * @param  array<string, mixed>  $clawbacks
     */
    public function __construct(
        public array $lines,
        public array $totals,
        public FiscalAdvice $advice,
        public array $clawbacks,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'lines' => $this->lines,
            'totals' => $this->totals,
            'fiscal' => $this->advice->toArray(),
            'clawbacks' => $this->clawbacks,
        ];
    }
}
