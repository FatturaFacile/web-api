<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Commands;

/**
 * Calculate (and with `persist` save) the fair compensation of an employee inventor (Art. 64 CPI, Art. 332 CO).
 */
final readonly class CalculateInventorAwardCommand
{
    /**
     * @param  array<string, mixed>  $data  legal_regime, invention_category, patent_value, annual_salary, company_contribution_pct, contribution_percentage, employee_id, external_inventor_name, currency
     */
    public function __construct(public ?string $familyId, public array $data, public bool $persist, public ?string $userId) {}
}
