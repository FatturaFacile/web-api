<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Services;

use Modules\IntellectualProperty\Domain\Enums\AwardRegime;
use Modules\IntellectualProperty\Domain\Enums\InventionCategory;

/**
 * Fair compensation of an employee inventor (equo premio): Art. 64 CPI (D.Lgs. 30/2005) in Italy and Art. 332 CO in Switzerland.
 *
 * fair value = patent value x inventor contribution x (1 - company contribution)
 * A service invention is presumed paid by the salary: the share of the fair value that the salary already remunerates is deducted. The Swiss
 * practice weighs the position and the salary of the employee, so the award can be capped as a multiple of the annual salary. All the parameters are
 * reference values of config/intellectual_property.php.
 */
final class InventorAwardCalculator
{
    /**
     * @param  array<string, mixed>  $config  the `inventor_award` configuration
     */
    public function __construct(private readonly array $config) {}

    public static function fromConfig(): self
    {
        return new self((array) config('intellectual_property.inventor_award'));
    }

    /**
     * @return array{award_amount: float, basis: array<string, mixed>}
     */
    public function calculate(
        AwardRegime $regime,
        InventionCategory $category,
        float $patentValue,
        float $annualSalary,
        float $companyContributionPct,
        float $inventorContributionPct,
        ?float $salaryInclusionPct = null,
    ): array {
        $companyShare = min(100.0, max(0.0, $companyContributionPct)) / 100;
        $inventorShare = min(100.0, max(0.0, $inventorContributionPct)) / 100;

        $fairValue = max(0.0, $patentValue) * $inventorShare * (1 - $companyShare);
        $factor = (float) ($this->config['category_factor'][$regime->value][$category->value] ?? 1.0);
        $adjusted = $fairValue * $factor;

        $inclusionPct = $category === InventionCategory::SERVICE_INVENTION
            ? min(100.0, max(0.0, $salaryInclusionPct ?? (float) ($this->config['service_salary_inclusion_pct'][$regime->value] ?? 0.0)))
            : 0.0;
        $salaryOffset = $adjusted * $inclusionPct / 100;
        $award = max(0.0, $adjusted - $salaryOffset);

        $capMultiple = $this->config['salary_cap_multiple'][$regime->value] ?? null;
        $cap = $capMultiple !== null && $annualSalary > 0 ? round($annualSalary * (float) $capMultiple, 2) : null;
        $capped = $cap !== null && $award > $cap;

        if ($capped) {
            $award = $cap;
        }

        return [
            'award_amount' => round($award, 2),
            'basis' => [
                'regime' => $regime->value,
                'category' => $category->value,
                'patent_value' => round($patentValue, 2),
                'annual_salary' => round($annualSalary, 2),
                'company_contribution_pct' => round($companyContributionPct, 2),
                'inventor_contribution_pct' => round($inventorContributionPct, 2),
                'fair_value' => round($fairValue, 2),
                'category_factor' => $factor,
                'salary_inclusion_pct' => $inclusionPct,
                'salary_offset' => round($salaryOffset, 2),
                'salary_cap' => $cap,
                'capped' => $capped,
            ],
        ];
    }
}
