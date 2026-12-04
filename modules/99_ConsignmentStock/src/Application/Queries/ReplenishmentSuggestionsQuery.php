<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Queries;

use App\Models\Contact;
use App\Models\Product;
use Modules\ConsignmentStock\Domain\Enums\AgreementStatus;
use Modules\ConsignmentStock\Domain\Enums\LotStatus;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;

/** Min-Max replenishment: the products whose open quantity at the partner fell to the minimum of an active agreement, with the quantity that refills to the maximum. */
final class ReplenishmentSuggestionsQuery
{
    /**
     * @return list<array<string, mixed>>
     */
    public function execute(?string $agreementId = null): array
    {
        $agreements = ConsignmentAndApprovalStockAgreement::query()
            ->where('status', AgreementStatus::Active->value)
            ->whereNotNull('min_stock_threshold')
            ->when($agreementId !== null, static fn ($query) => $query->whereKey($agreementId))
            ->get();

        if ($agreements->isEmpty()) {
            return [];
        }

        $lots = ConsignmentStockLotPosition::query()->whereIn('agreement_id', $agreements->pluck('id')->all())->get();
        $products = Product::query()->whereIn('id', $lots->pluck('product_id')->unique()->all())->get()->keyBy('id');
        $partners = Contact::query()->whereIn('id', $agreements->pluck('partner_id')->unique()->all())->get()->keyBy('id');
        $suggestions = [];

        foreach ($agreements as $agreement) {
            $own = $lots->where('agreement_id', $agreement->id);

            foreach ($own->pluck('product_id')->unique() as $productId) {
                $remaining = round((float) $own->where('product_id', $productId)->whereIn('status', LotStatus::openValues())->sum('remaining_open_qty_at_partner'), 4);

                if ($remaining > $agreement->min_stock_threshold) {
                    continue;
                }

                $target = $agreement->max_stock_threshold ?? $agreement->min_stock_threshold * 2;
                $suggested = round(max(0.0, $target - $remaining), 4);

                if ($suggested <= 0.0) {
                    continue;
                }

                $partner = $partners[$agreement->partner_id] ?? null;
                $suggestions[] = [
                    'agreement_id' => (string) $agreement->id,
                    'partner_name' => (string) ($partner?->company_name ?: trim((string) $partner?->first_name.' '.(string) $partner?->last_name)),
                    'direction' => $agreement->direction->value,
                    'product_id' => (string) $productId,
                    'product_name' => (string) ($products[$productId]->name ?? $productId),
                    'remaining_qty' => $remaining,
                    'min_stock_threshold' => $agreement->min_stock_threshold,
                    'max_stock_threshold' => $agreement->max_stock_threshold,
                    'suggested_qty' => $suggested,
                ];
            }
        }

        return $suggestions;
    }
}
