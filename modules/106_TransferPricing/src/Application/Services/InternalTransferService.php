<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\TransferPricing\Domain\Enums\InternalPricingRule;
use Modules\TransferPricing\Domain\Exceptions\TransferPricingException;
use Modules\TransferPricing\Domain\Services\Cents;
use Modules\TransferPricing\Models\InternalTransfer;

/**
 * Internal department-to-department transfers priced at standard cost, at the internal transfer price or at cost plus, so the P&L and the ROCE / ROI of
 * every responsibility center are exact.
 */
final class InternalTransferService
{
    public function __construct(private readonly ResponsibilityCenterService $centers) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, InternalTransfer>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return InternalTransfer::query()
            ->with(['fromCenter', 'toCenter'])
            ->when(! empty($filters['center_id']), fn ($query) => $query->where(fn ($inner) => $inner->where('from_center_id', (string) $filters['center_id'])->orWhere('to_center_id', (string) $filters['center_id'])))
            ->when(! empty($filters['from']), fn ($query) => $query->whereDate('transfer_date', '>=', CarbonImmutable::parse((string) $filters['from'])->toDateString()))
            ->when(! empty($filters['to']), fn ($query) => $query->whereDate('transfer_date', '<=', CarbonImmutable::parse((string) $filters['to'])->toDateString()))
            ->orderByDesc('transfer_date')
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): InternalTransfer
    {
        $from = $this->centers->find((string) $data['from_center_id']);
        $this->centers->find((string) $data['to_center_id']);

        if ((string) $data['from_center_id'] === (string) $data['to_center_id']) {
            throw TransferPricingException::because('same_center_transfer');
        }

        $rule = isset($data['pricing_rule']) ? InternalPricingRule::from((string) $data['pricing_rule']) : $from->internal_transfer_pricing_rule;
        $quantity = (float) ($data['quantity'] ?? 1);
        $standard = (int) round($quantity * (float) $data['unit_cost'] * 100);
        $markupPct = $rule === InternalPricingRule::COST_PLUS ? (float) ($data['markup_pct'] ?? $from->internal_markup_pct) : 0.0;

        $amount = match ($rule) {
            InternalPricingRule::STANDARD_COST => $standard,
            InternalPricingRule::TRANSFER_PRICE => isset($data['transfer_price']) && $data['transfer_price'] !== ''
                ? (int) round($quantity * (float) $data['transfer_price'] * 100)
                : throw TransferPricingException::because('transfer_price_required'),
            InternalPricingRule::COST_PLUS => $standard + Cents::percent($standard, $markupPct),
        };

        $transfer = InternalTransfer::query()->create([
            'from_center_id' => $data['from_center_id'],
            'to_center_id' => $data['to_center_id'],
            'transfer_date' => $data['transfer_date'],
            'description' => $data['description'],
            'quantity' => $quantity,
            'unit_cost' => $data['unit_cost'],
            'pricing_rule' => $rule->value,
            'markup_pct' => $markupPct,
            'standard_cost_amount' => Cents::format($standard),
            'amount' => Cents::format($amount),
            'currency' => $from->currency,
            'reference' => $data['reference'] ?? null,
            'created_by' => $userId,
        ]);

        return $transfer->load(['fromCenter', 'toCenter']);
    }

    public function delete(string $id): void
    {
        (InternalTransfer::query()->find($id) ?? throw TransferPricingException::because('center_not_found', [], 404))->delete();
    }
}
