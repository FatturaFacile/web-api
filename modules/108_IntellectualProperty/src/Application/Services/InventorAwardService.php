<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Arr;
use Modules\HumanResources\Models\Employee;
use Modules\IntellectualProperty\Domain\Enums\AwardPaymentStatus;
use Modules\IntellectualProperty\Domain\Enums\AwardRegime;
use Modules\IntellectualProperty\Domain\Enums\InventionCategory;
use Modules\IntellectualProperty\Domain\Exceptions\IntellectualPropertyException;
use Modules\IntellectualProperty\Domain\Services\InventorAwardCalculator;
use Modules\IntellectualProperty\Models\IpInventorAward;

/**
 * Employee inventors and their fair compensation (equo premio): Art. 64 CPI (IT) and Art. 332 CO (CH). The award is calculated from the patent value, the
 * salary and the contribution of the company and kept with the basis of the calculation; it then goes through approval and payment.
 */
final class InventorAwardService
{
    public function __construct(
        private readonly InventorAwardCalculator $calculator,
        private readonly PortfolioService $portfolio,
    ) {}

    /**
     * @param  array<string, mixed>  $data  legal_regime, invention_category, patent_value, annual_salary, company_contribution_pct, contribution_percentage, salary_inclusion_pct
     * @return array{award_amount: float, basis: array<string, mixed>}
     */
    public function preview(array $data): array
    {
        return $this->calculator->calculate(
            AwardRegime::from((string) $data['legal_regime']),
            InventionCategory::from((string) $data['invention_category']),
            (float) $data['patent_value'],
            (float) ($data['annual_salary'] ?? 0),
            (float) ($data['company_contribution_pct'] ?? 0),
            (float) $data['contribution_percentage'],
            isset($data['salary_inclusion_pct']) ? (float) $data['salary_inclusion_pct'] : null,
        );
    }

    /**
     * @return Collection<int, IpInventorAward>
     */
    public function forFamily(string $familyId): Collection
    {
        return IpInventorAward::query()->where('ip_family_id', $familyId)->orderBy('created_at')->get();
    }

    /**
     * @throws IntellectualPropertyException award_not_found
     */
    public function find(string $id): IpInventorAward
    {
        return IpInventorAward::query()->find($id) ?? throw IntellectualPropertyException::because('award_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws IntellectualPropertyException inventor_required | employee_not_found | contribution_exceeds_total
     */
    public function create(string $familyId, array $data, ?string $userId): IpInventorAward
    {
        $family = $this->portfolio->family($familyId);
        $this->assertInventor($data);
        $this->assertContribution($familyId, (float) $data['contribution_percentage'], null);
        $result = $this->preview($data);

        return IpInventorAward::query()->create(Arr::only($data, ['employee_id', 'external_inventor_name', 'contribution_percentage', 'legal_regime', 'invention_category']) + [
            'ip_family_id' => (string) $family->id,
            'award_calculation_basis' => $result['basis'],
            'award_amount' => $result['award_amount'],
            'currency' => $data['currency'] ?? 'EUR',
            'payment_status' => AwardPaymentStatus::CALCULATED->value,
            'created_by' => $userId,
        ])->refresh();
    }

    /**
     * A paid award is final.
     *
     * @param  array<string, mixed>  $data
     *
     * @throws IntellectualPropertyException award_paid
     */
    public function update(string $id, array $data): IpInventorAward
    {
        $award = $this->find($id);

        if ($award->payment_status === AwardPaymentStatus::PAID) {
            throw IntellectualPropertyException::because('award_paid');
        }

        $this->assertInventor($data);
        $this->assertContribution((string) $award->ip_family_id, (float) $data['contribution_percentage'], (string) $award->id);
        $result = $this->preview($data);

        $award->update(Arr::only($data, ['employee_id', 'external_inventor_name', 'contribution_percentage', 'legal_regime', 'invention_category']) + [
            'award_calculation_basis' => $result['basis'],
            'award_amount' => $result['award_amount'],
            'currency' => $data['currency'] ?? $award->currency,
            'payment_status' => AwardPaymentStatus::CALCULATED->value,
        ]);

        return $award->refresh();
    }

    /**
     * @throws IntellectualPropertyException award_invalid_transition
     */
    public function approve(string $id): IpInventorAward
    {
        $award = $this->find($id);

        if ($award->payment_status !== AwardPaymentStatus::CALCULATED) {
            throw IntellectualPropertyException::because('award_invalid_transition');
        }

        $award->update(['payment_status' => AwardPaymentStatus::APPROVED->value]);

        return $award->refresh();
    }

    /**
     * @throws IntellectualPropertyException award_invalid_transition
     */
    public function pay(string $id, string $paidDate): IpInventorAward
    {
        $award = $this->find($id);

        if ($award->payment_status !== AwardPaymentStatus::APPROVED) {
            throw IntellectualPropertyException::because('award_invalid_transition');
        }

        $award->update(['payment_status' => AwardPaymentStatus::PAID->value, 'paid_date' => $paidDate]);

        return $award->refresh();
    }

    public function delete(string $id): void
    {
        $award = $this->find($id);

        if ($award->payment_status === AwardPaymentStatus::PAID) {
            throw IntellectualPropertyException::because('award_paid');
        }

        $award->delete();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertInventor(array $data): void
    {
        $employeeId = $data['employee_id'] ?? null;

        if ($employeeId === null && empty($data['external_inventor_name'])) {
            throw IntellectualPropertyException::because('inventor_required');
        }

        if ($employeeId !== null && ! Employee::query()->whereKey((string) $employeeId)->exists()) {
            throw IntellectualPropertyException::because('employee_not_found', [], 404);
        }
    }

    /**
     * The shares of the inventors of a family cannot exceed 100%.
     */
    private function assertContribution(string $familyId, float $share, ?string $ignoreId): void
    {
        $others = (float) IpInventorAward::query()->where('ip_family_id', $familyId)
            ->when($ignoreId, static fn ($query, string $id) => $query->whereKeyNot($id))
            ->sum('contribution_percentage');

        if ($others + $share > 100.0 + 0.001) {
            throw IntellectualPropertyException::because('contribution_exceeds_total', ['total' => round($others + $share, 2)]);
        }
    }
}
