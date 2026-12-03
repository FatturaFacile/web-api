<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services;

use Modules\AiGovernance\Application\Services\Concerns\RunsInTenant;
use Modules\AiGovernance\Models\AiTokenBudget;

/**
 * Budgets of the AI consumption: the caps of the company, of a department, of a user or of a feature, with their consumption of the billing period.
 */
final class BudgetService
{
    use RunsInTenant;

    public function __construct(private readonly TokenConsumptionBudgetService $consumption) {}

    /**
     * @return list<array{budget: AiTokenBudget, usage: array<string, mixed>}>
     */
    public function list(string $tenantId, ?string $period = null): array
    {
        return AiTokenBudget::query()
            ->where('tenant_id', $tenantId)
            ->orderBy('created_at')
            ->get()
            ->map(fn (AiTokenBudget $budget): array => ['budget' => $budget, 'usage' => $this->consumption->usage($budget, $period)])
            ->all();
    }

    public function find(string $tenantId, string $id): AiTokenBudget
    {
        return AiTokenBudget::query()->where('tenant_id', $tenantId)->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data  validated payload
     */
    public function create(string $tenantId, array $data, ?string $userId): AiTokenBudget
    {
        return $this->inTenant($tenantId, static fn (): AiTokenBudget => AiTokenBudget::query()->create($data + ['tenant_id' => $tenantId, 'created_by' => $userId, 'period_type' => 'monthly']));
    }

    /**
     * @param  array<string, mixed>  $data  validated payload
     */
    public function update(string $tenantId, string $id, array $data): AiTokenBudget
    {
        return $this->inTenant($tenantId, function () use ($tenantId, $id, $data): AiTokenBudget {
            $budget = $this->find($tenantId, $id);
            $budget->fill($data)->save();

            return $budget->refresh();
        });
    }

    public function delete(string $tenantId, string $id): void
    {
        $this->inTenant($tenantId, fn () => $this->find($tenantId, $id)->delete());
    }

    /**
     * @return array{budget: AiTokenBudget, usage: array<string, mixed>}
     */
    public function withUsage(AiTokenBudget $budget): array
    {
        return ['budget' => $budget, 'usage' => $this->consumption->usage($budget)];
    }
}
