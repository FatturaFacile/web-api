<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Services;

use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Carbon;
use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;
use Modules\ConsignmentStock\Domain\ValueObjects\Allocation;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\Procurement\Contracts\ProcurementServiceInterface;
use Modules\Procurement\DTOs\CreatePurchaseOrderDTO;
use Modules\Procurement\Models\Supplier;

/**
 * Generates the document of a consumption: the sales invoice of an active consignment (every line cites the number and the date of the original DDT) or the
 * purchase order of a passive consignment (the self-invoice draft, citing the delivery note of the supplier). Documents are created as drafts.
 */
final class ConsignmentDocumentGenerator
{
    public function __construct(
        private readonly InvoicingServiceInterface $invoicing,
        private readonly ProcurementServiceInterface $procurement,
        private readonly ConsignmentDictionary $dictionary,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @param  list<Allocation>  $allocations
     * @return array{type: string, id: string, number: ?string, net: float, gross: float}
     */
    public function generate(ConsignmentAndApprovalStockAgreement $agreement, array $allocations, bool $expiry): array
    {
        return $agreement->direction->isOutbound()
            ? $this->salesInvoice($agreement, $allocations, $expiry)
            : $this->purchaseOrder($agreement, $allocations, $expiry);
    }

    /**
     * @param  list<Allocation>  $allocations
     * @return array{type: string, id: string, number: ?string, net: float, gross: float}
     */
    private function salesInvoice(ConsignmentAndApprovalStockAgreement $agreement, array $allocations, bool $expiry): array
    {
        $locale = app()->getLocale();
        $products = Product::query()->whereIn('id', array_unique(array_map(static fn (Allocation $a): string => $a->productId, $allocations)))->get()->keyBy('id');

        $items = array_map(fn (Allocation $a): array => [
            'product_id' => $a->productId,
            'description' => $this->lineDescription($locale, (string) ($products[$a->productId]->name ?? $a->productId), $a),
            'quantity' => $a->quantity,
            'unit_price' => $a->unitPrice,
            'tax_rate' => $a->taxRate,
        ], $allocations);

        $invoice = $this->invoicing->createInvoice([
            'tenant_id' => $this->tenantContext->getTenantId(),
            'contact_id' => $agreement->partner_id,
            'notes' => $this->dictionary->text($locale, $expiry ? 'CONSIGNMENT.DOC.INVOICE_NOTE_EXPIRY' : 'CONSIGNMENT.DOC.INVOICE_NOTE', ['ddt' => $this->ddtList($allocations)]),
            'created_by' => auth()->id(),
        ], $items);

        return ['type' => 'sales_invoice', 'id' => (string) $invoice->id, 'number' => $invoice->invoice_number, 'net' => (float) $invoice->total_net, 'gross' => (float) $invoice->total_gross];
    }

    /**
     * @param  list<Allocation>  $allocations
     * @return array{type: string, id: string, number: ?string, net: float, gross: float}
     */
    private function purchaseOrder(ConsignmentAndApprovalStockAgreement $agreement, array $allocations, bool $expiry): array
    {
        $locale = app()->getLocale();
        $supplier = Supplier::query()->where('contact_id', $agreement->partner_id)->orWhere('id', $agreement->partner_id)->first();

        if ($supplier === null) {
            throw ConsignmentRuleViolation::because('NO_SUPPLIER_FOR_PARTNER');
        }

        $products = Product::query()->whereIn('id', array_unique(array_map(static fn (Allocation $a): string => $a->productId, $allocations)))->get()->keyBy('id');

        $order = $this->procurement->createPurchaseOrder(new CreatePurchaseOrderDTO(
            supplierId: (string) $supplier->id,
            orderDate: now()->toDateString(),
            expectedDeliveryDate: now()->toDateString(),
            lines: array_map(fn (Allocation $a): array => [
                'description' => $this->lineDescription($locale, (string) ($products[$a->productId]->name ?? $a->productId), $a),
                'quantity_ordered' => $a->quantity,
                'unit_price' => $a->unitPrice,
                'uom' => (string) ($products[$a->productId]->unit_measure ?? 'PZ'),
                'tax_rate' => $a->taxRate,
            ], $allocations),
            notes: $this->dictionary->text($locale, $expiry ? 'CONSIGNMENT.DOC.PO_NOTE_EXPIRY' : 'CONSIGNMENT.DOC.PO_NOTE', ['ddt' => $this->ddtList($allocations)]),
            tenantId: (string) $this->tenantContext->getTenantId(),
            creatorUserId: auth()->id() !== null ? (string) auth()->id() : null,
        ));

        return ['type' => 'purchase_order', 'id' => (string) $order->id, 'number' => $order->po_number ?? null, 'net' => (float) $order->total_net, 'gross' => (float) $order->total_gross];
    }

    /** "Product - DDT n. X of dd/mm/yyyy (lot L)" on every document line. */
    private function lineDescription(string $locale, string $productName, Allocation $allocation): string
    {
        $key = $allocation->batchOrSerialNumber !== null && $allocation->batchOrSerialNumber !== '' ? 'CONSIGNMENT.DOC.LINE_DDT_LOT' : 'CONSIGNMENT.DOC.LINE_DDT';

        return $this->dictionary->text($locale, $key, [
            'product' => $productName,
            'ddt' => (string) $allocation->ddtNumber,
            'date' => $allocation->ddtDate !== null ? Carbon::parse($allocation->ddtDate)->format('d/m/Y') : '',
            'lot' => (string) $allocation->batchOrSerialNumber,
        ]);
    }

    /**
     * @param  list<Allocation>  $allocations
     */
    private function ddtList(array $allocations): string
    {
        $references = [];

        foreach ($allocations as $allocation) {
            if ($allocation->ddtNumber === null) {
                continue;
            }

            $references[$allocation->ddtNumber] = $allocation->ddtNumber.($allocation->ddtDate !== null ? ' ('.Carbon::parse($allocation->ddtDate)->format('d/m/Y').')' : '');
        }

        return implode(', ', array_values($references));
    }
}
