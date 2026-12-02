<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Infrastructure\Persistence;

use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Application\Services\TenantProfile;
use Modules\FxHedgingTreasury\Domain\Enums\AllocationStatus;
use Modules\FxHedgingTreasury\Domain\Enums\CommercialItemType;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Models\ContractAllocation;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Reads the open amount of the commercial documents an FX contract can be allocated to: customer invoices and confirmed sales orders (the company
 * sells the currency: receivable side), supplier invoices and purchase orders (the company buys it: payable side).
 */
final readonly class CommercialItemResolver
{
    public const array OPEN_SALES_ORDER_STATUSES = ['confirmed', 'approved', 'in_production', 'in_fulfillment', 'shipped'];

    public const array OPEN_PURCHASE_ORDER_STATUSES = ['sent', 'confirmed', 'partially_received'];

    public function __construct(private TenantProfile $profile) {}

    /**
     * @return array{currency: string, outstanding: string, reference: string|null, due_date: string|null, side: string}
     *
     * @throws FxHedgingException item_not_found, item_not_open
     */
    public function resolve(CommercialItemType $type, string $id): array
    {
        $tenantId = $this->profile->tenantId();

        $item = match ($type) {
            CommercialItemType::CustomerInvoice => $this->customerInvoice($tenantId, $id),
            CommercialItemType::SupplierInvoice => $this->supplierInvoice($tenantId, $id),
            CommercialItemType::SalesOrder => $this->salesOrder($tenantId, $id),
            CommercialItemType::PurchaseOrder => $this->purchaseOrder($tenantId, $id),
        };

        if (! Dec::isPositive($item['outstanding'])) {
            throw FxHedgingException::because('item_not_open', ['reference' => (string) $item['reference']]);
        }

        return $item;
    }

    /** Amount of the item already allocated to open (not yet settled) contract allocations. */
    public function allocatedElsewhere(CommercialItemType $type, string $id, ?string $exceptAllocationId = null): string
    {
        $query = ContractAllocation::query()->where('item_type', $type->value)->where('item_id', $id)->where('status', AllocationStatus::Open->value);

        if ($exceptAllocationId !== null) {
            $query->whereKeyNot($exceptAllocationId);
        }

        $total = '0';

        foreach ($query->get(['allocated_amount', 'settled_amount']) as $allocation) {
            $total = Dec::add($total, Dec::sub((string) $allocation->allocated_amount, (string) $allocation->settled_amount));
        }

        return Dec::money($total);
    }

    /**
     * @return array{currency: string, outstanding: string, reference: string|null, due_date: string|null, side: string}
     */
    private function customerInvoice(string $tenantId, string $id): array
    {
        $row = DB::table('invoices')->where('tenant_id', $tenantId)->whereNull('deleted_at')->where('id', $id)->first();

        if ($row === null) {
            throw FxHedgingException::because('item_not_found', [], 404);
        }

        return [
            'currency' => strtoupper((string) $row->currency),
            'outstanding' => Dec::money(Dec::sub((string) $row->total_gross, (string) ($row->total_paid ?? 0))),
            'reference' => $row->invoice_number === null ? null : (string) $row->invoice_number,
            'due_date' => ($row->due_date ?? $row->date) === null ? null : substr((string) ($row->due_date ?? $row->date), 0, 10),
            'side' => 'receivable',
        ];
    }

    /**
     * @return array{currency: string, outstanding: string, reference: string|null, due_date: string|null, side: string}
     */
    private function supplierInvoice(string $tenantId, string $id): array
    {
        $row = DB::table('passive_invoices')->where('tenant_id', $tenantId)->whereNull('deleted_at')->where('id', $id)->first();

        if ($row === null) {
            throw FxHedgingException::because('item_not_found', [], 404);
        }

        return [
            'currency' => strtoupper((string) $row->currency),
            'outstanding' => Dec::money(Dec::sub((string) $row->total_amount, (string) ($row->total_paid ?? 0))),
            'reference' => $row->invoice_number === null ? null : (string) $row->invoice_number,
            'due_date' => ($row->due_date ?? $row->date) === null ? null : substr((string) ($row->due_date ?? $row->date), 0, 10),
            'side' => 'payable',
        ];
    }

    /**
     * @return array{currency: string, outstanding: string, reference: string|null, due_date: string|null, side: string}
     */
    private function salesOrder(string $tenantId, string $id): array
    {
        $row = DB::table('sales_orders')->where('tenant_id', $tenantId)->whereNull('deleted_at')->where('id', $id)->first();

        if ($row === null) {
            throw FxHedgingException::because('item_not_found', [], 404);
        }

        if (! in_array((string) $row->status, self::OPEN_SALES_ORDER_STATUSES, true)) {
            throw FxHedgingException::because('item_not_open', ['reference' => (string) $row->order_number]);
        }

        $open = Dec::sub('1', Dec::div((string) ($row->invoiced_percentage ?? 0), '100'));

        return [
            'currency' => strtoupper((string) $row->currency),
            'outstanding' => Dec::money(Dec::mul((string) $row->total_gross, $open)),
            'reference' => (string) $row->order_number,
            'due_date' => $this->date($row->confirmed_delivery_date ?? $row->requested_delivery_date ?? $row->due_date ?? $row->date),
            'side' => 'receivable',
        ];
    }

    /**
     * @return array{currency: string, outstanding: string, reference: string|null, due_date: string|null, side: string}
     */
    private function purchaseOrder(string $tenantId, string $id): array
    {
        $row = DB::table('purchase_orders')->where('tenant_id', $tenantId)->whereNull('deleted_at')->where('id', $id)->first();

        if ($row === null) {
            throw FxHedgingException::because('item_not_found', [], 404);
        }

        if (! in_array((string) $row->status, self::OPEN_PURCHASE_ORDER_STATUSES, true)) {
            throw FxHedgingException::because('item_not_open', ['reference' => (string) ($row->po_number ?? $row->order_number)]);
        }

        $invoiced = number_format((float) DB::table('passive_invoices')->where('tenant_id', $tenantId)->whereNull('deleted_at')->where('purchase_order_id', $id)->sum('total_amount'), 2, '.', '');

        return [
            'currency' => strtoupper((string) $row->currency),
            'outstanding' => Dec::money(Dec::sub((string) $row->total_gross, $invoiced)),
            'reference' => (string) ($row->po_number ?? $row->order_number),
            'due_date' => $this->date($row->promised_delivery_date ?? $row->expected_delivery_date ?? $row->delivery_due_date ?? $row->date),
            'side' => 'payable',
        ];
    }

    private function date(mixed $value): ?string
    {
        return $value === null ? null : substr((string) $value, 0, 10);
    }
}
