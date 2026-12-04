<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Handlers;

use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\ConsignmentStock\Application\Commands\DispatchGoodsToConsignmentOrApprovalWarehouseCommand;
use Modules\ConsignmentStock\Application\Services\ConsignmentDictionary;
use Modules\ConsignmentStock\Domain\Enums\AgreementStatus;
use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\Procurement\Contracts\ProcurementServiceInterface;
use Modules\Procurement\DTOs\CreatePurchaseOrderDTO;
use Modules\Procurement\Models\Supplier;

/**
 * One-click Min-Max restock: an active consignment at the customer is refilled with a new dispatch (DDT), a passive consignment with a draft purchase order to
 * the supplier.
 */
final class ReplenishHandler
{
    public function __construct(
        private readonly DispatchGoodsHandler $dispatch,
        private readonly ProcurementServiceInterface $procurement,
        private readonly ConsignmentDictionary $dictionary,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @param  list<array{product_id: string, quantity: float|int|string}>  $lines
     * @return array{delivery_note_id: ?string, purchase_order_id: ?string}
     */
    public function handle(string $agreementId, array $lines, ?string $originWarehouseId, ?string $userId): array
    {
        $agreement = ConsignmentAndApprovalStockAgreement::query()->findOrFail($agreementId);

        if ($agreement->status !== AgreementStatus::Active) {
            throw ConsignmentRuleViolation::because('AGREEMENT_NOT_ACTIVE');
        }

        if ($lines === []) {
            throw ConsignmentRuleViolation::because('NO_LINES');
        }

        if ($agreement->direction->isOutbound()) {
            $result = $this->dispatch->handle(new DispatchGoodsToConsignmentOrApprovalWarehouseCommand(
                agreementId: (string) $agreement->id,
                lines: array_map(static fn (array $line): array => ['product_id' => (string) $line['product_id'], 'quantity' => (float) $line['quantity']], $lines),
                originWarehouseId: $originWarehouseId,
                userId: $userId,
            ));

            return ['delivery_note_id' => $result['delivery_note_id'], 'purchase_order_id' => null];
        }

        $supplier = Supplier::query()->where('contact_id', $agreement->partner_id)->orWhere('id', $agreement->partner_id)->first();

        if ($supplier === null) {
            throw ConsignmentRuleViolation::because('NO_SUPPLIER_FOR_PARTNER');
        }

        $products = Product::query()->whereIn('id', array_map(static fn (array $line): string => (string) $line['product_id'], $lines))->get()->keyBy('id');

        $order = DB::transaction(fn () => $this->procurement->createPurchaseOrder(new CreatePurchaseOrderDTO(
            supplierId: (string) $supplier->id,
            orderDate: now()->toDateString(),
            expectedDeliveryDate: now()->toDateString(),
            lines: array_map(static fn (array $line): array => [
                'description' => (string) ($products[(string) $line['product_id']]->name ?? $line['product_id']),
                'quantity_ordered' => (float) $line['quantity'],
                'unit_price' => (float) ($products[(string) $line['product_id']]->cost_price ?? 0),
                'uom' => (string) ($products[(string) $line['product_id']]->unit_measure ?? 'PZ'),
                'tax_rate' => (float) ($products[(string) $line['product_id']]->tax_rate ?? 0),
            ], $lines),
            notes: $this->dictionary->text(app()->getLocale(), 'CONSIGNMENT.DOC.PO_NOTE_REPLENISH', ['agreement' => $agreement->agreement_number]),
            tenantId: (string) $this->tenantContext->getTenantId(),
            creatorUserId: $userId,
        )));

        return ['delivery_note_id' => null, 'purchase_order_id' => (string) $order->id];
    }
}
