<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services\Compliance;

use Modules\PrintDesigner\Domain\Enums\ZoneType;
use Modules\PrintDesigner\Domain\Support\ComplianceContext;
use Modules\PrintDesigner\Domain\Support\Violation;

/**
 * Runs every compliance strategy that applies to a template.
 */
final class LayoutComplianceChecker
{
    /**
     * @param  list<IPrintLayoutComplianceStrategy>  $strategies
     */
    public function __construct(private readonly array $strategies) {}

    /**
     * @return list<Violation>
     */
    public function check(ComplianceContext $context): array
    {
        $violations = [];

        foreach ($this->strategies as $strategy) {
            if ($strategy->supports($context)) {
                array_push($violations, ...$strategy->check($context));
            }
        }

        return $violations;
    }

    /**
     * The compliance badges of a template: SIX certified (the Swiss payment part is locked and valid) and FatturaPA compliant.
     *
     * @param  list<Violation>  $violations
     * @return array{six_certified: bool, fattura_pa_compliant: bool}
     */
    public function badges(ComplianceContext $context, array $violations): array
    {
        $errors = array_filter($violations, static fn (Violation $violation): bool => $violation->isError());
        $swiss = $context->zone(ZoneType::SWISS_QR_BILL) !== null;
        $italian = $context->zone(ZoneType::ITALIAN_COURTESY_FOOTER) !== null;

        return [
            'six_certified' => $swiss && $errors === [],
            'fattura_pa_compliant' => $italian && $errors === [],
        ];
    }
}
