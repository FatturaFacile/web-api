<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Domain\ValueObjects;

/** Revenue and cost lines of one job order in one basis (standard / budget or actual). All amounts have two decimals. */
final readonly class JobMarginFigures
{
    /**
     * @param  numeric-string  $revenue  accrued revenue (valore della produzione)
     * @param  numeric-string  $directMaterials
     * @param  numeric-string  $directLabor
     * @param  numeric-string  $subcontracting
     * @param  numeric-string  $indirectLabor
     * @param  numeric-string  $industrialOverhead
     * @param  numeric-string  $generalAdmin
     */
    public function __construct(
        public string $revenue = '0.00',
        public string $directMaterials = '0.00',
        public string $directLabor = '0.00',
        public string $subcontracting = '0.00',
        public string $indirectLabor = '0.00',
        public string $industrialOverhead = '0.00',
        public string $generalAdmin = '0.00',
    ) {}
}
