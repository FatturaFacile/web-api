<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Handlers;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\ElectronicsRepair\Application\Services\NumberSequence;
use Modules\ElectronicsRepair\Domain\Enums\RmaStatus;
use Modules\ElectronicsRepair\Domain\Exceptions\RepairException;
use Modules\ElectronicsRepair\Models\PartVariant;
use Modules\ElectronicsRepair\Models\RepairTicket;
use Modules\ElectronicsRepair\Models\RmaClaim;
use Modules\ElectronicsRepair\Models\TicketPart;

/**
 * Spare parts: the catalogue of quality variants with the drawer stock, the parts fitted on a ticket (scanned by barcode) and the supplier
 * RMA of the defective ones.
 */
final class PartsHandler
{
    public function __construct(private readonly NumberSequence $numbers) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function saveVariant(array $data, ?string $id = null): PartVariant
    {
        $variant = $id === null ? new PartVariant : PartVariant::query()->findOrFail($id);
        $variant->fill(array_intersect_key($data, array_flip([
            'product_id', 'sku', 'barcode', 'part_name', 'brand', 'device_model', 'quality_tier', 'drawer_bin', 'stock_quantity', 'reorder_level',
            'retail_price', 'b2b_price', 'unit_cost', 'supplier_warranty_months', 'supplier_name', 'is_active',
        ])))->save();

        return $variant;
    }

    /**
     * Receives or corrects stock of a drawer (the delta may be negative).
     *
     * @throws RepairException variant_not_found, stock_below_zero
     */
    public function adjustStock(string $variantId, int $delta): PartVariant
    {
        return DB::transaction(function () use ($variantId, $delta): PartVariant {
            $variant = PartVariant::query()->whereKey($variantId)->lockForUpdate()->first() ?? throw RepairException::because('variant_not_found', [], 404);

            if ($variant->stock_quantity + $delta < 0) {
                throw RepairException::because('stock_below_zero', ['available' => $variant->stock_quantity]);
            }

            $variant->forceFill(['stock_quantity' => $variant->stock_quantity + $delta])->save();

            return $variant;
        });
    }

    /**
     * Fits a part on a ticket: the variant is found by the scanned barcode (or its id). Stock is deducted when the bench work is completed.
     *
     * @param  array<string, mixed>  $data  barcode | variant_id, quantity, serial_or_batch
     *
     * @throws RepairException ticket_not_found, ticket_closed, part_not_found, insufficient_stock
     */
    public function fit(string $ticketId, array $data): TicketPart
    {
        return DB::transaction(function () use ($ticketId, $data): TicketPart {
            $ticket = RepairTicket::query()->whereKey($ticketId)->lockForUpdate()->first() ?? throw RepairException::because('ticket_not_found', [], 404);

            if (! $ticket->status->isOnBench()) {
                throw RepairException::because('ticket_closed');
            }

            $variant = isset($data['variant_id'])
                ? PartVariant::query()->find((string) $data['variant_id'])
                : PartVariant::query()->where('barcode', (string) ($data['barcode'] ?? ''))->where('is_active', true)->first();

            if ($variant === null) {
                throw RepairException::because('part_not_found', [], 404);
            }

            $quantity = max(1, (int) ($data['quantity'] ?? 1));

            if ($variant->stock_quantity < $quantity) {
                throw RepairException::because('insufficient_stock', ['sku' => $variant->sku, 'available' => $variant->stock_quantity]);
            }

            return TicketPart::query()->create([
                'ticket_id' => $ticket->id,
                'variant_id' => $variant->id,
                'barcode' => $variant->barcode,
                'description' => $variant->part_name,
                'quality_tier' => $variant->quality_tier->value,
                'serial_or_batch' => $data['serial_or_batch'] ?? null,
                'quantity' => $quantity,
                'unit_price' => $ticket->b2b_dealer_account_id !== null ? $variant->b2b_price : $variant->retail_price,
            ]);
        });
    }

    /**
     * @throws RepairException part_not_found, part_deducted
     */
    public function removePart(string $partId): void
    {
        $part = TicketPart::query()->find($partId) ?? throw RepairException::because('part_not_found', [], 404);

        if ($part->stock_deducted) {
            throw RepairException::because('part_deducted');
        }

        $part->delete();
    }

    /**
     * Flags a fitted part as defective and opens the RMA claim with the supplier of its variant.
     *
     * @throws RepairException part_not_found, rma_exists
     */
    public function flagDefective(string $partId, ?string $note): RmaClaim
    {
        return DB::transaction(function () use ($partId, $note): RmaClaim {
            $part = TicketPart::query()->whereKey($partId)->lockForUpdate()->first() ?? throw RepairException::because('part_not_found', [], 404);

            if ($part->rmaClaim()->exists()) {
                throw RepairException::because('rma_exists');
            }

            $part->forceFill(['is_defective' => true, 'defect_note' => $note])->save();

            return RmaClaim::query()->create([
                'ticket_part_id' => $part->id,
                'rma_number' => $this->numbers->next(RmaClaim::class, 'rma_number', 'RMA'),
                'supplier_name' => (string) ($part->variant?->supplier_name ?? '-'),
                'status' => RmaStatus::OPEN->value,
                'reason' => $note,
            ]);
        });
    }

    /**
     * @param  array<string, mixed>  $data  status, tracking_code, credit_note_reference, credit_amount
     *
     * @throws RepairException rma_not_found, rma_closed
     */
    public function updateClaim(string $claimId, array $data): RmaClaim
    {
        $claim = RmaClaim::query()->find($claimId) ?? throw RepairException::because('rma_not_found', [], 404);

        if (in_array($claim->status, [RmaStatus::CREDITED, RmaStatus::REJECTED], true)) {
            throw RepairException::because('rma_closed');
        }

        $status = RmaStatus::from((string) ($data['status'] ?? $claim->status->value));
        $claim->fill(array_intersect_key($data, array_flip(['tracking_code', 'credit_note_reference', 'credit_amount'])));
        $claim->status = $status;

        if ($status === RmaStatus::SHIPPED && $claim->shipped_at === null) {
            $claim->shipped_at = Carbon::now();
        }

        if (in_array($status, [RmaStatus::CREDITED, RmaStatus::REJECTED], true)) {
            $claim->resolved_at = Carbon::now();
        }

        $claim->save();

        return $claim;
    }
}
