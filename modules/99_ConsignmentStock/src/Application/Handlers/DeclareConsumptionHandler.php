<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Handlers;

use App\Models\Product;
use Illuminate\Support\Carbon;
use Illuminate\Support\Collection;
use Modules\ConsignmentStock\Application\Commands\DeclareConsignmentConsumptionAndInvoiceCommand;
use Modules\ConsignmentStock\Application\Services\ConsumptionPoster;
use Modules\ConsignmentStock\Application\Services\LotLedger;
use Modules\ConsignmentStock\Domain\Enums\AgreementStatus;
use Modules\ConsignmentStock\Domain\Enums\DeclarationType;
use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;
use Modules\ConsignmentStock\Domain\Services\FifoAllocator;
use Modules\ConsignmentStock\Domain\Services\ShelfDifferenceCalculator;
use Modules\ConsignmentStock\Domain\ValueObjects\Allocation;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentConsumptionDeclaration;

/**
 * Declaration of the consumption, directly or by the difference of a shelf count, allocated strictly FIFO against the oldest lot positions. The preview returns
 * the allocation with the original DDT of every row without changing anything.
 */
final class DeclareConsumptionHandler
{
    public function __construct(
        private readonly LotLedger $ledger,
        private readonly FifoAllocator $fifo,
        private readonly ShelfDifferenceCalculator $difference,
        private readonly ConsumptionPoster $poster,
    ) {}

    /**
     * @return array{declaration: ?ConsignmentConsumptionDeclaration, declaration_type: string, lines: list<array<string, mixed>>, total_net: float, total_gross: float, generated_document_type: ?string, generated_document_id: ?string, replenishment_alerts: list<array<string, mixed>>}
     */
    public function handle(DeclareConsignmentConsumptionAndInvoiceCommand $command): array
    {
        $agreement = ConsignmentAndApprovalStockAgreement::query()->findOrFail($command->agreementId);

        if ($agreement->status === AgreementStatus::Terminated) {
            throw ConsignmentRuleViolation::because('AGREEMENT_NOT_ACTIVE');
        }

        if ($command->lines === []) {
            throw ConsignmentRuleViolation::because('NO_LINES');
        }

        $shelf = $command->mode === DeclareConsignmentConsumptionAndInvoiceCommand::MODE_SHELF_DIFFERENCE;
        $products = Product::query()->whereIn('id', array_map(static fn (array $line): string => (string) $line['product_id'], $command->lines))->get()->keyBy('id');
        $planned = [];
        $allocations = [];

        foreach ($command->lines as $line) {
            $productId = (string) $line['product_id'];
            $lots = $this->ledger->openLots($agreement, $productId);
            $open = round($lots->sum('remaining_open_qty_at_partner'), 4);

            if ($shelf) {
                if (! isset($line['counted_remaining_qty'])) {
                    throw ConsignmentRuleViolation::because('COUNT_REQUIRED');
                }

                $counted = (float) $line['counted_remaining_qty'];
                $consumed = $this->difference->consumed($open, $counted);
            } else {
                $counted = null;
                $consumed = round((float) ($line['consumed_qty'] ?? 0), 4);
            }

            $lineAllocations = $consumed > 0.0 ? $this->fifo->allocate($this->ledger->balances($lots), $consumed) : [];
            $allocations = array_merge($allocations, $lineAllocations);

            $planned[] = [
                'product_id' => $productId,
                'product_name' => (string) ($products[$productId]->name ?? $productId),
                'remaining_open_qty' => $open,
                'counted_remaining_qty' => $counted,
                'consumed_qty' => $consumed,
                'allocations' => array_map(static fn (Allocation $a): array => $a->toArray(), $lineAllocations),
            ];
        }

        $net = round(array_sum(array_map(static fn (Allocation $a): float => $a->netAmount(), $allocations)), 2);
        $gross = round(array_sum(array_map(static fn (Allocation $a): float => $a->netAmount() * (1 + $a->taxRate / 100), $allocations)), 2);
        $type = $shelf ? DeclarationType::ShelfDifferenceInventory : DeclarationType::PeriodicDeclaration;

        if ($command->preview) {
            return $this->result(null, $type, $planned, $net, $gross, null, null, $this->alerts($agreement, $allocations, $products));
        }

        if ($allocations === []) {
            throw ConsignmentRuleViolation::because('NOTHING_CONSUMED');
        }

        $declaration = $this->poster->post($agreement, $allocations, $type, Carbon::parse($command->periodDate ?? now()->toDateString()), $command->notes, $command->reportedByUserId);

        return $this->result($declaration, $type, $planned, (float) $declaration->total_net, (float) $declaration->total_gross, $declaration->generated_document_type, $declaration->generated_invoice_or_self_invoice_id, $this->alerts($agreement, [], $products));
    }

    /**
     * @param  list<array<string, mixed>>  $planned
     * @param  list<array<string, mixed>>  $alerts
     * @return array{declaration: ?ConsignmentConsumptionDeclaration, declaration_type: string, lines: list<array<string, mixed>>, total_net: float, total_gross: float, generated_document_type: ?string, generated_document_id: ?string, replenishment_alerts: list<array<string, mixed>>}
     */
    private function result(?ConsignmentConsumptionDeclaration $declaration, DeclarationType $type, array $planned, float $net, float $gross, ?string $documentType, ?string $documentId, array $alerts): array
    {
        return [
            'declaration' => $declaration,
            'declaration_type' => $type->value,
            'lines' => $planned,
            'total_net' => $net,
            'total_gross' => $gross,
            'generated_document_type' => $documentType,
            'generated_document_id' => $documentId,
            'replenishment_alerts' => $alerts,
        ];
    }

    /**
     * Products whose open quantity at the partner is at or below the minimum of the agreement once the allocations are applied (for a preview the allocations
     * are subtracted from the open lots; after the posting the lots are already lowered).
     *
     * @param  list<Allocation>  $pending
     * @param  Collection<string, Product>|\Illuminate\Database\Eloquent\Collection<string, Product>  $products
     * @return list<array<string, mixed>>
     */
    private function alerts(ConsignmentAndApprovalStockAgreement $agreement, array $pending, $products): array
    {
        if ($agreement->min_stock_threshold === null) {
            return [];
        }

        $left = [];

        foreach ($this->ledger->openLots($agreement) as $lot) {
            $left[$lot->product_id] = ($left[$lot->product_id] ?? 0.0) + $lot->remaining_open_qty_at_partner;
        }

        foreach ($pending as $allocation) {
            $left[$allocation->productId] = ($left[$allocation->productId] ?? 0.0) - $allocation->quantity;
        }

        $alerts = [];

        foreach ($products as $productId => $product) {
            $remaining = round(max(0.0, $left[$productId] ?? 0.0), 4);

            if ($remaining > $agreement->min_stock_threshold) {
                continue;
            }

            $target = $agreement->max_stock_threshold ?? $agreement->min_stock_threshold * 2;
            $alerts[] = [
                'product_id' => (string) $productId,
                'product_name' => (string) $product->name,
                'remaining_qty' => $remaining,
                'min_stock_threshold' => $agreement->min_stock_threshold,
                'suggested_qty' => round(max(0.0, $target - $remaining), 4),
            ];
        }

        return $alerts;
    }
}
