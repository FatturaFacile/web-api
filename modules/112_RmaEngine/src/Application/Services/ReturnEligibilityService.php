<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Services;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockSerialNumber;
use Modules\Returns\Models\Rma as LegacyRma;
use Modules\Returns\Support\Decimal;
use Modules\RmaEngine\Application\Support\ReturnSource;
use Modules\RmaEngine\Application\Support\RmaError;
use Modules\RmaEngine\Domain\Enums\ReturnReasonCode;
use Modules\RmaEngine\Models\RmaPolicy;

/**
 * Return eligibility (CreateRmaRequestCommand rules): the return window counted from the date of the invoice, order or POS receipt, the warranty
 * terms, the lot and serial history of the goods (Mod 053) against the original sale and the quantity that can still be returned of every line
 * (what other returns already took back is deducted, so a line is never returned beyond what was sold).
 */
final readonly class ReturnEligibilityService
{
    /** Reasons judged against the warranty period instead of the return window. */
    private const array WarrantyReasons = ['defective', 'warranty_claim'];

    public function __construct(private RmaPolicyResolver $policies) {}

    /**
     * What the workbench shows when a source is picked: the window and warranty state and every line with the quantity still returnable.
     *
     * @return array<string, mixed>
     */
    public function describe(string $tenantId, ReturnSource $source, ?string $legalEntityId): array
    {
        $policy = $this->policies->for($tenantId, $legalEntityId);
        $today = Carbon::parse(now()->toDateString());

        return [
            'type' => $source->type,
            'id' => $source->id,
            'number' => $source->number,
            'date' => $source->date->toDateString(),
            'customer_id' => $source->customerId,
            'fiscal_country' => $source->country->value,
            'currency' => $source->currency,
            'window_days' => $policy->return_window_days,
            'within_window' => $this->withinWindow($source, $policy, $today),
            'warranty_ends_on' => $this->warrantyEnd($source, $policy)->toDateString(),
            'within_warranty' => ! $this->warrantyEnd($source, $policy)->lt($today),
            'days_since_sale' => max(0, (int) $source->date->copy()->startOfDay()->diffInDays($today, false)),
            'lines' => array_values(array_map(function (array $line) use ($source): array {
                $returned = $this->alreadyReturned($source->type, $line['id'], null);

                return [
                    'source_line_id' => $line['id'],
                    'product_id' => $line['product_id'],
                    'description' => $line['description'],
                    'quantity_sold' => $line['quantity'],
                    'quantity_returned' => Decimal::round($returned, 4),
                    'quantity_available' => Decimal::round(max('0', Decimal::sub($line['quantity'], $returned)), 4),
                    'unit_price' => $line['unit_price'],
                    'tax_rate' => $line['tax_rate'],
                ];
            }, $source->lines)),
        ];
    }

    /**
     * Validates the requested lines against the source and returns the lines ready to be stored.
     *
     * @param  list<array<string, mixed>>  $lines
     * @return array{lines: list<array<string, mixed>>, window_overridden: bool}
     */
    public function validate(string $tenantId, ReturnSource $source, array $lines, ?string $legalEntityId, string $customerId, bool $overrideWindow, bool $mayOverride, ?string $exceptRmaId = null): array
    {
        if ($source->customerId !== null && $source->customerId !== $customerId) {
            throw RmaError::on('customer_id', 'create.customer_mismatch');
        }

        $policy = $this->policies->for($tenantId, $legalEntityId);
        $today = Carbon::parse(now()->toDateString());
        $windowOpen = $this->withinWindow($source, $policy, $today);
        $warrantyOpen = ! $this->warrantyEnd($source, $policy)->lt($today);
        $overridden = false;
        $requested = [];
        $resolved = [];

        foreach ($lines as $index => $line) {
            $sourceLine = $source->lines[(string) ($line['source_line_id'] ?? '')] ?? null;

            if ($sourceLine === null) {
                throw RmaError::on("lines.{$index}.source_line_id", 'create.line_not_of_source');
            }

            $quantity = Decimal::round($line['requested_qty'], 4);

            if (! Decimal::isPositive($quantity)) {
                throw RmaError::on("lines.{$index}.requested_qty", 'create.quantity_positive');
            }

            $reason = ReturnReasonCode::from((string) $line['return_reason_code']);
            $warrantyBound = in_array($reason->value, self::WarrantyReasons, true);
            $serial = $this->serialOf($tenantId, $sourceLine['product_id'], $line['serial_number'] ?? null, $source, $customerId, $policy);
            $lot = $this->lotOf($tenantId, $sourceLine['product_id'], $line['lot_number'] ?? null, $policy);
            $warrantyOpenForLine = $serial !== null && $serial->warranty_end_date !== null ? ! Carbon::parse($serial->warranty_end_date)->lt($today) : $warrantyOpen;

            if ($warrantyBound && ! $warrantyOpenForLine) {
                throw RmaError::on("lines.{$index}.return_reason_code", 'create.warranty_expired', ['months' => $policy->warranty_months]);
            }

            if (! $warrantyBound && ! $windowOpen) {
                if (! $overrideWindow) {
                    throw RmaError::on('override_window', 'create.window_expired', ['days' => $policy->return_window_days]);
                }

                if (! $mayOverride) {
                    throw RmaError::on('override_window', 'create.override_not_allowed');
                }

                $overridden = true;
            }

            $requested[$sourceLine['id']] = Decimal::add($requested[$sourceLine['id']] ?? '0', $quantity);
            $available = Decimal::sub($sourceLine['quantity'], $this->alreadyReturned($source->type, $sourceLine['id'], $exceptRmaId));

            if (Decimal::compare($requested[$sourceLine['id']], $available) > 0) {
                throw RmaError::on("lines.{$index}.requested_qty", 'create.quantity_exceeds', [
                    'available' => Decimal::round(max('0', $available), 4),
                    'line' => $sourceLine['description'],
                ]);
            }

            if ($serial !== null && $this->serialInOpenRma($tenantId, (string) $line['serial_number'], $exceptRmaId)) {
                throw RmaError::on("lines.{$index}.serial_number", 'create.serial_already_returned', ['serial' => (string) $line['serial_number']]);
            }

            $resolved[] = [
                'original_order_line_id' => $source->type === ReturnSource::SalesOrder ? $sourceLine['id'] : null,
                'original_invoice_line_id' => $source->type === ReturnSource::Invoice ? $sourceLine['id'] : null,
                'original_pos_line_id' => $source->type === ReturnSource::PosSale ? $sourceLine['id'] : null,
                'product_id' => $sourceLine['product_id'],
                'description' => $sourceLine['description'],
                'requested_qty' => $quantity,
                'unit_price' => $sourceLine['unit_price'],
                'tax_rate' => $sourceLine['tax_rate'],
                'return_reason_code' => $reason,
                'lot_number' => $line['lot_number'] ?? null,
                'serial_number' => $line['serial_number'] ?? null,
                'lot_or_serial_id' => $lot?->id ?? $serial?->stock_lot_id,
                'supplier_id' => $lot?->supplier_id,
                'photo_attachments' => $line['photo_attachments'] ?? null,
            ];
        }

        return ['lines' => $resolved, 'window_overridden' => $overridden];
    }

    /**
     * The quantity of a source line that other returns already took back or still hold: requested while the return is requested, approved while it
     * is on its way, received afterwards, plus the returns of the legacy returns module on the same invoice or order line.
     */
    public function alreadyReturned(string $sourceType, string $lineId, ?string $exceptRmaId): string
    {
        $column = match ($sourceType) {
            ReturnSource::Invoice => 'original_invoice_line_id',
            ReturnSource::SalesOrder => 'original_order_line_id',
            default => 'original_pos_line_id',
        };
        $total = '0';
        $rows = DB::table('rma_authorization_lines')
            ->join('rma_authorizations', 'rma_authorizations.id', '=', 'rma_authorization_lines.rma_id')
            ->where('rma_authorization_lines.'.$column, $lineId)
            ->whereNull('rma_authorization_lines.deleted_at')
            ->whereNull('rma_authorizations.deleted_at')
            ->where('rma_authorizations.status', '!=', 'rejected')
            ->when($exceptRmaId !== null, static fn ($query) => $query->where('rma_authorizations.id', '!=', $exceptRmaId))
            ->get(['rma_authorization_lines.requested_qty', 'rma_authorization_lines.approved_qty', 'rma_authorization_lines.received_qty', 'rma_authorizations.status']);

        foreach ($rows as $row) {
            $counts = match ($row->status) {
                'requested' => $row->requested_qty,
                'approved', 'in_transit' => $row->approved_qty,
                default => $row->received_qty,
            };
            $total = Decimal::add($total, $counts);
        }

        $legacyColumn = match ($sourceType) {
            ReturnSource::Invoice => 'invoice_item_id',
            ReturnSource::SalesOrder => 'sales_order_item_id',
            default => null,
        };

        if ($legacyColumn !== null) {
            $legacy = DB::table('returns_rma_lines')
                ->join('returns_rmas', 'returns_rmas.id', '=', 'returns_rma_lines.rma_id')
                ->where('returns_rma_lines.'.$legacyColumn, $lineId)
                ->whereNull('returns_rma_lines.deleted_at')
                ->whereNull('returns_rmas.deleted_at')
                ->whereIn('returns_rmas.status', LegacyRma::CountingStatuses)
                ->get(['returns_rma_lines.quantity', 'returns_rma_lines.quantity_received', 'returns_rmas.status']);

            foreach ($legacy as $row) {
                $total = Decimal::add($total, in_array($row->status, [LegacyRma::Requested, LegacyRma::Approved], true) ? $row->quantity : $row->quantity_received);
            }
        }

        return $total;
    }

    public function warrantyEnd(ReturnSource $source, RmaPolicy $policy): Carbon
    {
        return $source->date->copy()->addMonths($policy->warranty_months);
    }

    private function withinWindow(ReturnSource $source, RmaPolicy $policy, Carbon $today): bool
    {
        return ! $source->date->copy()->startOfDay()->addDays($policy->return_window_days)->lt($today);
    }

    private function lotOf(string $tenantId, string $productId, mixed $lotNumber, RmaPolicy $policy): ?StockLot
    {
        if (! is_string($lotNumber) || $lotNumber === '') {
            return null;
        }

        $lot = StockLot::query()->where('tenant_id', $tenantId)->where('lot_number', $lotNumber)->where('product_id', $productId)->first();

        if ($lot === null && $policy->require_lot_match) {
            throw RmaError::on('lines', 'create.lot_unknown', ['lot' => $lotNumber]);
        }

        return $lot;
    }

    private function serialOf(string $tenantId, string $productId, mixed $serialNumber, ReturnSource $source, string $customerId, RmaPolicy $policy): ?StockSerialNumber
    {
        if (! is_string($serialNumber) || $serialNumber === '') {
            return null;
        }

        $serial = StockSerialNumber::query()->where('tenant_id', $tenantId)->where('serial_number', $serialNumber)->where('product_id', $productId)->first();

        if ($serial === null) {
            if ($policy->require_lot_match) {
                throw RmaError::on('lines', 'create.serial_unknown', ['serial' => $serialNumber]);
            }

            return null;
        }

        $soldTo = $serial->customer_id ?? $serial->contact_id;
        $soldOn = $serial->invoice_id;

        if (($soldTo !== null && (string) $soldTo !== $customerId) || ($soldOn !== null && $source->type === ReturnSource::Invoice && (string) $soldOn !== $source->id)) {
            throw RmaError::on('lines', 'create.serial_not_sold_to_customer', ['serial' => $serialNumber]);
        }

        return $serial;
    }

    private function serialInOpenRma(string $tenantId, string $serialNumber, ?string $exceptRmaId): bool
    {
        return DB::table('rma_authorization_lines')
            ->join('rma_authorizations', 'rma_authorizations.id', '=', 'rma_authorization_lines.rma_id')
            ->where('rma_authorization_lines.tenant_id', $tenantId)
            ->where('rma_authorization_lines.serial_number', $serialNumber)
            ->whereNull('rma_authorization_lines.deleted_at')
            ->whereNull('rma_authorizations.deleted_at')
            ->whereNotIn('rma_authorizations.status', ['rejected', 'settled'])
            ->when($exceptRmaId !== null, static fn ($query) => $query->where('rma_authorizations.id', '!=', $exceptRmaId))
            ->exists();
    }
}
