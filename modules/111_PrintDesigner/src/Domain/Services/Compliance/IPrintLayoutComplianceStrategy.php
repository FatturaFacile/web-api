<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services\Compliance;

use Modules\PrintDesigner\Domain\Support\ComplianceContext;
use Modules\PrintDesigner\Domain\Support\Violation;

/**
 * A regulatory rule set a layout must satisfy before it is stored (Swiss SIX QR-bill style guide, Italian courtesy copy and DDT).
 */
interface IPrintLayoutComplianceStrategy
{
    /** Stable name of the strategy (used in logs and tests). */
    public function name(): string;

    /** Whether the rule set applies to the template (its zones and document type). */
    public function supports(ComplianceContext $context): bool;

    /**
     * @return list<Violation>
     */
    public function check(ComplianceContext $context): array;
}
