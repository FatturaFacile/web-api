<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Services\Sales\DocumentNumberingService;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Enums\AsnStatus;
use Modules\SupplierPortal\Enums\LogisticUnitType;
use Modules\SupplierPortal\Exceptions\OrderCollaborationException;
use Modules\SupplierPortal\Models\Asn;
use Modules\SupplierPortal\Models\AsnLine;
use Modules\SupplierPortal\Models\AsnLogisticUnit;
use Modules\SupplierPortal\Models\AsnLogisticUnitLine;
use Modules\SupplierPortal\Support\Sscc;

/**
 * Advance shipping notices of the suppliers: the supplier prepares a draft against one of its open orders (delivery note,
 * lines with lot and expiry, pallets and boxes with their SSCC), submits it, and can cancel it until the warehouse starts
 * receiving. The rules that keep the notice honest are checked on every save and again on submission, with the order
 * locked: shipped quantity within what is still open (plus the over-receipt tolerance), lot for lot tracked items, expiry
 * for items with a shelf life, valid and unique SSCC codes, quantities packed within the shipped ones.
 */
final readonly class AsnService
{
    public const string NumberSeries = 'asn';

    public function __construct(
        private SupplierSelfService $self,
        private AsnQuantityCalculator $quantities,
        private OrderLineTrackingResolver $tracking,
        private DocumentNumberingService $numbering,
        private OrderCollaborationNotifier $notifier,
        private SupplierPortalLedger $ledger,
    ) {}

    /**
     * Creates a draft notice on an order of the supplier.
     *
     * @param  array<string, mixed>  $data
     *
     * @throws OrderCollaborationException
     */
    public function create(Supplier $supplier, array $data, ?string $portalUserId = null): Asn
    {
        $order = $this->self->purchaseOrder($supplier, (string) $data['purchase_order_id']);

        $asn = DB::transaction(function () use ($supplier, $order, $data, $portalUserId): Asn {
            $locked = PurchaseOrder::query()->whereKey($order->id)->lockForUpdate()->firstOrFail();
            $this->assertReceivable($locked);

            $asn = Asn::create([
                'tenant_id' => $locked->tenant_id,
                'supplier_id' => $supplier->id,
                'purchase_order_id' => $locked->id,
                'asn_number' => $this->numbering->next(self::NumberSeries, null, (string) $locked->tenant_id)['number'],
                'supplier_ddt_number' => trim((string) $data['supplier_ddt_number']),
                'ship_date' => $data['ship_date'],
                'status' => AsnStatus::Draft->value,
                'created_by_user_id' => $portalUserId,
            ]);

            $this->write($asn, $locked, $supplier, $data);
            $this->ledger->record('SUPPLIER_ASN_CREATED', $asn, ['supplier_id' => $supplier->id, 'purchase_order_id' => $locked->id, 'asn_number' => $asn->asn_number]);

            return $asn;
        });

        return $this->withContent($asn);
    }

    /**
     * Replaces the content of a draft notice.
     *
     * @param  array<string, mixed>  $data
     *
     * @throws OrderCollaborationException
     */
    public function update(Supplier $supplier, string $asnId, array $data): Asn
    {
        $asn = DB::transaction(function () use ($supplier, $asnId, $data): Asn {
            $asn = $this->lockOwn($supplier, $asnId);

            if (! $asn->status->isEditable()) {
                throw OrderCollaborationException::because('asn_not_editable', ['status' => $asn->status->value]);
            }

            $order = PurchaseOrder::query()->whereKey($asn->purchase_order_id)->lockForUpdate()->firstOrFail();
            $this->assertReceivable($order);
            $this->write($asn, $order, $supplier, $data);
            $this->ledger->record('SUPPLIER_ASN_UPDATED', $asn, ['supplier_id' => $supplier->id, 'asn_number' => $asn->asn_number]);

            return $asn;
        });

        return $this->withContent($asn);
    }

    /**
     * Sends the draft to the buyer and the warehouse. Everything is checked again against the order as it is now.
     *
     * @throws OrderCollaborationException
     */
    public function submit(Supplier $supplier, string $asnId): Asn
    {
        $submitted = DB::transaction(function () use ($supplier, $asnId): Asn {
            $asn = $this->lockOwn($supplier, $asnId);

            if ($asn->status !== AsnStatus::Draft) {
                throw OrderCollaborationException::because('asn_not_submittable', ['status' => $asn->status->value]);
            }

            $order = PurchaseOrder::query()->whereKey($asn->purchase_order_id)->lockForUpdate()->firstOrFail();
            $this->assertReceivable($order);

            $lines = AsnLine::query()->where('asn_id', $asn->id)->orderBy('line_number')->get();

            if ($lines->isEmpty()) {
                throw OrderCollaborationException::because('asn_no_lines');
            }

            $this->validateLines($order, $asn->id, $lines->map(static fn (AsnLine $line): array => [
                'purchase_order_line_id' => (string) $line->purchase_order_line_id,
                'quantity_shipped' => (string) $line->quantity_shipped,
                'supplier_lot_number' => $line->supplier_lot_number,
                'production_date' => $line->production_date?->toDateString(),
                'lot_expiry_date' => $line->lot_expiry_date?->toDateString(),
            ])->all());

            $asn->update(['status' => AsnStatus::Submitted->value, 'submitted_at' => now()]);
            $this->ledger->record('SUPPLIER_ASN_SUBMITTED', $asn, ['supplier_id' => $supplier->id, 'purchase_order_id' => $order->id, 'asn_number' => $asn->asn_number]);

            return $asn;
        });

        $order = PurchaseOrder::query()->find($submitted->purchase_order_id);

        if ($order !== null) {
            $this->notifier->asnSubmitted($submitted, $order, $supplier);
        }

        return $this->withContent($submitted);
    }

    /**
     * Cancels a notice that the warehouse did not start receiving. The SSCC codes of its logistic units are released.
     *
     * @throws OrderCollaborationException
     */
    public function cancel(Supplier $supplier, string $asnId, ?string $reason): Asn
    {
        $asn = DB::transaction(function () use ($supplier, $asnId, $reason): Asn {
            $asn = $this->lockOwn($supplier, $asnId);

            if (! in_array($asn->status, [AsnStatus::Draft, AsnStatus::Submitted], true)) {
                throw OrderCollaborationException::because('asn_not_cancellable', ['status' => $asn->status->value]);
            }

            $released = $this->releaseUnits($asn);
            $asn->update(['status' => AsnStatus::Cancelled->value, 'cancelled_at' => now(), 'cancel_reason' => $reason !== null && trim($reason) !== '' ? trim($reason) : null]);
            $this->ledger->record('SUPPLIER_ASN_CANCELLED', $asn, ['supplier_id' => $supplier->id, 'asn_number' => $asn->asn_number, 'released_sscc' => $released]);

            return $asn;
        });

        return $this->withContent($asn);
    }

    /**
     * @param  array{status?: ?string, purchase_order_id?: ?string}  $filters
     */
    public function paginateForSupplier(Supplier $supplier, array $filters, int $perPage): LengthAwarePaginator
    {
        return Asn::query()
            ->with(['purchaseOrder'])
            ->where('tenant_id', $supplier->tenant_id)
            ->where('supplier_id', $supplier->id)
            ->when(! empty($filters['status']), static fn ($query) => $query->where('status', (string) $filters['status']))
            ->when(! empty($filters['purchase_order_id']), static fn ($query) => $query->where('purchase_order_id', (string) $filters['purchase_order_id']))
            ->orderByDesc('created_at')
            ->gridPaginate($perPage);
    }

    public function ownAsn(Supplier $supplier, string $asnId): Asn
    {
        return $this->withContent(Asn::query()->where('tenant_id', $supplier->tenant_id)->where('supplier_id', $supplier->id)->findOrFail($asnId));
    }

    /**
     * The incoming notices of the company. Drafts are the supplier's own work and never listed. Filters: status,
     * supplier_id, purchase_order_id, ddt (part of the supplier delivery note number), sscc.
     *
     * @param  array{status?: ?string, supplier_id?: ?string, purchase_order_id?: ?string, ddt?: ?string, sscc?: ?string}  $filters
     */
    public function paginateForTenant(string $tenantId, array $filters, int $perPage): LengthAwarePaginator
    {
        return Asn::query()
            ->with(['purchaseOrder', 'supplier'])
            ->where('tenant_id', $tenantId)
            ->where('status', '!=', AsnStatus::Draft->value)
            ->when(! empty($filters['status']), static fn ($query) => $query->where('status', (string) $filters['status']))
            ->when(! empty($filters['supplier_id']), static fn ($query) => $query->where('supplier_id', (string) $filters['supplier_id']))
            ->when(! empty($filters['purchase_order_id']), static fn ($query) => $query->where('purchase_order_id', (string) $filters['purchase_order_id']))
            ->when(! empty($filters['ddt']), static fn ($query) => $query->whereRaw('LOWER(supplier_ddt_number) LIKE ?', ['%'.mb_strtolower((string) $filters['ddt']).'%']))
            ->when(! empty($filters['sscc']), static fn ($query) => $query->whereIn('id', AsnLogisticUnit::query()->where('tenant_id', $tenantId)->where('sscc', Sscc::normalize((string) $filters['sscc']))->select('asn_id')))
            ->orderByDesc('created_at')
            ->gridPaginate($perPage);
    }

    /**
     * A notice of the company as the buyer or the warehouse sees it (never a draft).
     */
    public function forTenant(string $tenantId, string $asnId): Asn
    {
        return $this->withContent(Asn::query()->where('tenant_id', $tenantId)->where('status', '!=', AsnStatus::Draft->value)->findOrFail($asnId));
    }

    public function withContent(Asn $asn): Asn
    {
        return $asn->load(['lines', 'logisticUnits.unitLines', 'purchaseOrder', 'supplier']);
    }

    /**
     * Writes the header, the lines and the logistic units of a draft after checking them.
     *
     * @param  array<string, mixed>  $data
     */
    private function write(Asn $asn, PurchaseOrder $order, Supplier $supplier, array $data): void
    {
        $ddt = trim((string) $data['supplier_ddt_number']);
        $duplicate = Asn::query()
            ->where('tenant_id', $asn->tenant_id)
            ->where('supplier_id', $supplier->id)
            ->where('supplier_ddt_number', $ddt)
            ->where('status', '!=', AsnStatus::Cancelled->value)
            ->where('id', '!=', $asn->id)
            ->exists();

        if ($duplicate) {
            throw OrderCollaborationException::because('asn_ddt_duplicate', ['ddt' => $ddt]);
        }

        $inputLines = array_values((array) ($data['lines'] ?? []));

        if ($inputLines === []) {
            throw OrderCollaborationException::because('asn_no_lines');
        }

        $orderLines = $this->validateLines($order, $asn->id, $inputLines);
        $this->releaseUnits($asn);
        AsnLine::query()->where('asn_id', $asn->id)->forceDelete();

        $created = [];

        foreach ($inputLines as $index => $input) {
            $orderLine = $orderLines[(string) $input['purchase_order_line_id']];
            $tracking = $this->tracking->forLine($orderLine);

            $created[$index + 1] = AsnLine::create([
                'tenant_id' => $asn->tenant_id,
                'asn_id' => $asn->id,
                'line_number' => $index + 1,
                'purchase_order_line_id' => $orderLine->id,
                'stock_item_id' => $tracking['stock_item_id'],
                'item_sku' => $tracking['sku'],
                'description' => (string) $orderLine->description,
                'uom' => (string) $orderLine->uom,
                'quantity_shipped' => Decimal::of($input['quantity_shipped'], 4),
                'supplier_lot_number' => $this->text($input['supplier_lot_number'] ?? null),
                'production_date' => $input['production_date'] ?? null,
                'lot_expiry_date' => $input['lot_expiry_date'] ?? null,
                'notes' => $this->text($input['notes'] ?? null),
            ]);
        }

        $this->writeUnits($asn, $created, array_values((array) ($data['logistic_units'] ?? [])));

        $asn->update([
            'supplier_ddt_number' => $ddt,
            'supplier_ddt_date' => $data['supplier_ddt_date'] ?? null,
            'ship_date' => $data['ship_date'],
            'expected_arrival_date' => $data['expected_arrival_date'] ?? null,
            'carrier_name' => $this->text($data['carrier_name'] ?? null),
            'tracking_number' => $this->text($data['tracking_number'] ?? null),
            'packages_count' => $data['packages_count'] ?? null,
            'gross_weight_kg' => isset($data['gross_weight_kg']) ? Decimal::of($data['gross_weight_kg'], 3) : null,
            'notes' => $this->text($data['notes'] ?? null),
        ]);
    }

    /**
     * Quantity, lot and expiry rules of the lines against the order as it is now.
     *
     * @param  list<array<string, mixed>>  $lines
     * @return array<string, PurchaseOrderLine> the order lines the notice refers to, by id
     *
     * @throws OrderCollaborationException
     */
    private function validateLines(PurchaseOrder $order, string $excludeAsnId, array $lines): array
    {
        $orderLines = PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->get()->keyBy(static fn (PurchaseOrderLine $line): string => (string) $line->id)->all();
        $capacity = $this->quantities->forOrder($order, $excludeAsnId);
        $today = now()->toDateString();
        $shipped = [];

        foreach ($lines as $index => $input) {
            $number = $index + 1;
            $lineId = (string) ($input['purchase_order_line_id'] ?? '');
            $orderLine = $orderLines[$lineId] ?? throw OrderCollaborationException::because('asn_line_not_in_order', ['line' => $number]);
            $quantity = Decimal::of($input['quantity_shipped'] ?? null, 4);

            if (! Decimal::isPositive($quantity)) {
                throw OrderCollaborationException::because('asn_invalid_quantity', ['line' => $number]);
            }

            $tracking = $this->tracking->forLine($orderLine);
            $lot = $this->text($input['supplier_lot_number'] ?? null);
            $expiry = $input['lot_expiry_date'] ?? null;
            $production = $input['production_date'] ?? null;

            if ($tracking['lot_required'] && $lot === null) {
                throw OrderCollaborationException::because('asn_lot_required', ['line' => $number]);
            }

            if ($tracking['expiry_required'] && $expiry === null) {
                throw OrderCollaborationException::because('asn_expiry_required', ['line' => $number]);
            }

            if ($expiry !== null && $production !== null && (string) $expiry < (string) $production) {
                throw OrderCollaborationException::because('asn_expiry_before_production', ['line' => $number]);
            }

            if ($expiry !== null && (string) $expiry < $today) {
                throw OrderCollaborationException::because('asn_expiry_in_past', ['line' => $number]);
            }

            $shipped[$lineId] = Decimal::add($shipped[$lineId] ?? '0.0000', $quantity, 4);
        }

        foreach ($shipped as $lineId => $quantity) {
            $allowed = $capacity[$lineId]['max_shippable'] ?? '0.0000';

            if (Decimal::cmp($quantity, $allowed, 4) > 0) {
                throw OrderCollaborationException::because('asn_quantity_exceeds_open', ['line' => $orderLines[$lineId]->line_number, 'quantity' => $quantity, 'allowed' => $allowed]);
            }
        }

        return $orderLines;
    }

    /**
     * @param  array<int, AsnLine>  $lines  the lines just written, by line number
     * @param  list<array<string, mixed>>  $units
     *
     * @throws OrderCollaborationException
     */
    private function writeUnits(Asn $asn, array $lines, array $units): void
    {
        $seen = [];
        $packed = [];

        foreach ($units as $input) {
            $raw = (string) ($input['sscc'] ?? '');
            $code = Sscc::normalize($raw);

            if (! Sscc::isValid($code)) {
                throw OrderCollaborationException::because('asn_sscc_invalid', ['sscc' => $raw]);
            }

            if (isset($seen[$code]) || AsnLogisticUnit::query()->where('tenant_id', $asn->tenant_id)->where('sscc', $code)->exists()) {
                throw OrderCollaborationException::because('asn_sscc_duplicate', ['sscc' => $code]);
            }

            $seen[$code] = true;
            $unit = AsnLogisticUnit::create([
                'tenant_id' => $asn->tenant_id,
                'asn_id' => $asn->id,
                'sscc' => $code,
                'unit_type' => (string) ($input['unit_type'] ?? LogisticUnitType::Pallet->value),
                'gross_weight_kg' => isset($input['gross_weight_kg']) ? Decimal::of($input['gross_weight_kg'], 3) : null,
            ]);

            foreach (array_values((array) ($input['lines'] ?? [])) as $link) {
                $number = (int) ($link['line_number'] ?? 0);
                $line = $lines[$number] ?? throw OrderCollaborationException::because('asn_unit_line_unknown', ['sscc' => $code, 'line' => $number]);
                $quantity = Decimal::of($link['quantity'] ?? null, 4);

                if (! Decimal::isPositive($quantity)) {
                    throw OrderCollaborationException::because('asn_invalid_quantity', ['line' => $number]);
                }

                AsnLogisticUnitLine::create(['tenant_id' => $asn->tenant_id, 'logistic_unit_id' => $unit->id, 'asn_line_id' => $line->id, 'quantity' => $quantity]);
                $packed[$number] = Decimal::add($packed[$number] ?? '0.0000', $quantity, 4);
            }
        }

        foreach ($packed as $number => $quantity) {
            if (Decimal::cmp($quantity, (string) $lines[$number]->quantity_shipped, 4) > 0) {
                throw OrderCollaborationException::because('asn_unit_quantity_exceeds_line', ['line' => $number]);
            }
        }
    }

    /**
     * Deletes the logistic units of a notice for good (their SSCC codes become reusable) and returns the codes.
     *
     * @return list<string>
     */
    private function releaseUnits(Asn $asn): array
    {
        $units = AsnLogisticUnit::query()->where('asn_id', $asn->id)->get();
        $codes = $units->pluck('sscc')->map(static fn (mixed $code): string => (string) $code)->values()->all();

        if ($units->isNotEmpty()) {
            AsnLogisticUnitLine::query()->whereIn('logistic_unit_id', $units->pluck('id')->all())->forceDelete();
            AsnLogisticUnit::query()->where('asn_id', $asn->id)->forceDelete();
        }

        return $codes;
    }

    /**
     * @throws OrderCollaborationException when the order cannot receive goods any more
     */
    private function assertReceivable(PurchaseOrder $order): void
    {
        if (! in_array((string) $order->status, OrderWorkspaceService::CollaborationStatuses, true)) {
            throw OrderCollaborationException::because('order_not_receivable', ['status' => (string) $order->status]);
        }
    }

    private function lockOwn(Supplier $supplier, string $asnId): Asn
    {
        return Asn::query()
            ->where('tenant_id', $supplier->tenant_id)
            ->where('supplier_id', $supplier->id)
            ->whereKey($asnId)
            ->lockForUpdate()
            ->firstOrFail();
    }

    private function text(mixed $value): ?string
    {
        return is_string($value) && trim($value) !== '' ? trim($value) : null;
    }
}
