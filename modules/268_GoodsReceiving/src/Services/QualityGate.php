<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use Illuminate\Support\Collection;
use Illuminate\Support\Facades\Schema;
use Modules\GoodsReceiving\Enums\QcScope;
use Modules\GoodsReceiving\Models\QcRule;
use Modules\Inventory\Models\StockItem;
use Modules\QualityInspection\Domain\Enums\TriggerStage;
use Modules\QualityInspection\Services\ControlPlanService;

/**
 * Decides whether the goods of a line need an incoming quality inspection and so go to quarantine. The most specific protocol wins: the item, then
 * its category, then the supplier. Without a protocol of the module, an active mandatory incoming control plan of the quality module (Mod 066) for the
 * product of the item decides.
 */
final class QualityGate
{
    /** @var Collection<int, QcRule>|null */
    private ?Collection $rules = null;

    public function __construct(private readonly ControlPlanService $plans) {}

    public function requiresInspection(?StockItem $item, string $supplierId): bool
    {
        if ($item === null) {
            return false;
        }

        $rules = $this->rules();

        $scopes = [
            [QcScope::Item, (string) $item->id],
            [QcScope::ItemCategory, (string) $item->category_id],
            [QcScope::Supplier, $supplierId],
        ];

        foreach ($scopes as [$scope, $scopeId]) {
            $rule = $rules->first(static fn (QcRule $candidate): bool => $candidate->scope_type === $scope && (string) $candidate->scope_id === $scopeId);

            if ($rule !== null) {
                return $rule->is_required;
            }
        }

        return $this->hasMandatoryControlPlan($item);
    }

    private function hasMandatoryControlPlan(StockItem $item): bool
    {
        if ($item->product_id === null || ! Schema::hasTable('qi_control_plans')) {
            return false;
        }

        return $this->plans->applicable(TriggerStage::INBOUND_GOODS_RECEIPT, (string) $item->product_id)
            ->contains(static fn ($plan): bool => (bool) $plan->is_mandatory);
    }

    /**
     * @return Collection<int, QcRule>
     */
    private function rules(): Collection
    {
        return $this->rules ??= QcRule::query()->get();
    }
}
