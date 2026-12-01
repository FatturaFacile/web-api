<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Handlers;

use App\Models\Contact;
use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use DomainException;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use InvalidArgumentException;
use Modules\ConsignmentStock\Application\Commands\DispatchGoodsToConsignmentOrApprovalWarehouseCommand;
use Modules\ConsignmentStock\Application\Services\ConsignmentRegisterWriter;
use Modules\ConsignmentStock\Application\Services\VirtualWarehouseProvisioner;
use Modules\ConsignmentStock\Domain\Enums\AgreementStatus;
use Modules\ConsignmentStock\Domain\Enums\AgreementType;
use Modules\ConsignmentStock\Domain\Enums\LotStatus;
use Modules\ConsignmentStock\Domain\Enums\RegisterMovementType;
use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;
use Modules\ConsignmentStock\Domain\Fiscal\FiscalStrategyResolver;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;
use Modules\Invoicing\Models\SalesDeliveryNote;
use Modules\Logistics\Enums\DeliveryNoteType;
use Modules\Logistics\Enums\TransportReason;
use Modules\Logistics\Services\DeliveryNoteService;
use Modules\Logistics\Services\WarehouseStockService;

/**
 * Dispatch to the consignment / approval warehouse. Outbound: provisions the virtual warehouse at the partner, issues a DDT that does not transfer the ownership
 * (no revenue, no VAT) and creates the lot positions with their statutory deadline. Inbound: books the goods of the supplier in the virtual warehouse (they stay
 * off our balance sheet) quoting the delivery note of the supplier.
 */
final class DispatchGoodsHandler
{
    public function __construct(
        private readonly VirtualWarehouseProvisioner $warehouses,
        private readonly DeliveryNoteService $deliveryNotes,
        private readonly WarehouseStockService $stock,
        private readonly ConsignmentRegisterWriter $register,
        private readonly FiscalStrategyResolver $strategies,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array{delivery_note_id: ?string, ddt_number: ?string, lots: list<ConsignmentStockLotPosition>}
     */
    public function handle(DispatchGoodsToConsignmentOrApprovalWarehouseCommand $command): array
    {
        $agreement = ConsignmentAndApprovalStockAgreement::query()->findOrFail($command->agreementId);

        if ($agreement->status !== AgreementStatus::Active) {
            throw ConsignmentRuleViolation::because('AGREEMENT_NOT_ACTIVE');
        }

        if ($command->lines === []) {
            throw ConsignmentRuleViolation::because('NO_LINES');
        }

        $outbound = $agreement->direction->isOutbound();

        if ($outbound && $command->originWarehouseId === null) {
            throw ConsignmentRuleViolation::because('ORIGIN_WAREHOUSE_REQUIRED');
        }

        if (! $outbound && ($command->supplierDdtNumber === null || trim($command->supplierDdtNumber) === '')) {
            throw ConsignmentRuleViolation::because('SUPPLIER_DDT_REQUIRED');
        }

        $partner = Contact::query()->findOrFail($agreement->partner_id);
        $date = Carbon::parse($command->deliveryDate ?? now()->toDateString())->startOfDay();

        try {
            return DB::transaction(fn (): array => $this->dispatch($command, $agreement, $partner, $date, $outbound));
        } catch (DomainException|InvalidArgumentException $exception) {
            throw ConsignmentRuleViolation::because('DISPATCH_REFUSED', ['reason' => $exception->getMessage()]);
        }
    }

    /**
     * @return array{delivery_note_id: ?string, ddt_number: ?string, lots: list<ConsignmentStockLotPosition>}
     */
    private function dispatch(DispatchGoodsToConsignmentOrApprovalWarehouseCommand $command, ConsignmentAndApprovalStockAgreement $agreement, Contact $partner, Carbon $date, bool $outbound): array
    {
        $warehouse = $this->warehouses->provision($partner, $agreement->direction);

        if ($agreement->virtual_logical_warehouse_id !== $warehouse->id) {
            $agreement->forceFill(['virtual_logical_warehouse_id' => $warehouse->id])->save();
        }

        $products = Product::query()->whereIn('id', array_map(static fn (array $line): string => (string) $line['product_id'], $command->lines))->get()->keyBy('id');
        $lines = [];

        foreach ($command->lines as $line) {
            $product = $products[(string) $line['product_id']] ?? throw ConsignmentRuleViolation::because('PRODUCT_NOT_FOUND', ['product' => (string) $line['product_id']], 404);
            $quantity = (float) $line['quantity'];

            if ($quantity <= 0.0) {
                throw ConsignmentRuleViolation::because('QUANTITY_POSITIVE');
            }

            $lines[] = [
                'product' => $product,
                'quantity' => $quantity,
                'batch' => $line['batch_or_serial_number'] ?? null,
                'unit_price' => isset($line['unit_price']) ? (float) $line['unit_price'] : (float) ($outbound ? $product->sale_price : $product->cost_price),
                'tax_rate' => isset($line['tax_rate']) ? (float) $line['tax_rate'] : (float) $product->tax_rate,
            ];
        }

        $note = null;
        $ddtNumber = $command->supplierDdtNumber !== null ? trim($command->supplierDdtNumber) : null;

        if ($outbound) {
            $note = $this->issueDeliveryNote($command, $agreement, $partner, $warehouse->id, $date, $lines);
            $ddtNumber = (string) $note->ddt_number;
        } else {
            foreach ($lines as $line) {
                $this->stock->move((string) $line['product']->id, null, $warehouse->id, $line['quantity'], 'vendor_consignment_receipt', unitCost: (float) $line['product']->cost_price);
            }
        }

        $strategy = $this->strategies->for($agreement->fiscal_jurisdiction);
        $deadline = $strategy->deadline($date->toDateTimeImmutable(), $agreement->statutory_max_days_limit);
        $currency = (string) ($this->tenantContext->getTenant()?->default_currency ?? 'EUR');
        $created = [];

        foreach ($lines as $line) {
            $lot = ConsignmentStockLotPosition::create([
                'agreement_id' => $agreement->id,
                'source_delivery_note_ddt_id' => $note?->id,
                'source_ddt_number' => $ddtNumber,
                'source_ddt_date' => $date->toDateString(),
                'delivery_date' => $date->toDateString(),
                'statutory_1year_deadline_date' => $deadline->format('Y-m-d'),
                'product_id' => $line['product']->id,
                'batch_or_serial_number' => $line['batch'],
                'initial_delivered_qty' => $line['quantity'],
                'consumed_invoiced_qty' => 0,
                'returned_to_main_stock_qty' => 0,
                'remaining_open_qty_at_partner' => $line['quantity'],
                'agreed_unit_price_at_delivery' => $line['unit_price'],
                'currency' => $currency,
                'tax_rate' => $line['tax_rate'],
                'status' => LotStatus::Open->value,
            ]);

            $this->register->record($agreement, RegisterMovementType::Dispatch, [
                'lot_position_id' => (string) $lot->id,
                'product_id' => (string) $line['product']->id,
                'batch_or_serial_number' => $line['batch'],
                'loaded' => $line['quantity'],
                'ddt_number' => $ddtNumber,
                'ddt_date' => $date->toDateString(),
                'date' => $date->toDateString(),
            ]);

            $created[] = $lot;
        }

        return ['delivery_note_id' => $note?->id !== null ? (string) $note->id : null, 'ddt_number' => $ddtNumber, 'lots' => $created];
    }

    /**
     * @param  list<array{product: Product, quantity: float, batch: ?string, unit_price: float, tax_rate: float}>  $lines
     */
    private function issueDeliveryNote(DispatchGoodsToConsignmentOrApprovalWarehouseCommand $command, ConsignmentAndApprovalStockAgreement $agreement, Contact $partner, string $warehouseId, Carbon $date, array $lines): SalesDeliveryNote
    {
        $note = $this->deliveryNotes->create([
            'type' => DeliveryNoteType::CustomerConsignment->value,
            'contact_id' => (string) $partner->id,
            'origin_warehouse_id' => $command->originWarehouseId,
            'destination_warehouse_id' => $warehouseId,
            'transport_reason_code' => $this->reasonFor($agreement->agreement_type)->value,
            'date' => $date->toDateString(),
            'show_prices' => false,
            'notes' => $command->notes,
        ], array_map(static fn (array $line): array => [
            'product_id' => (string) $line['product']->id,
            'description' => (string) $line['product']->name,
            'quantity' => $line['quantity'],
            'unit_price' => $line['unit_price'],
            'tax_rate' => $line['tax_rate'],
            'uom' => $line['product']->unit_measure,
            'batch_number' => $line['batch'],
        ], $lines));

        return $this->deliveryNotes->issue($note);
    }

    private function reasonFor(AgreementType $type): TransportReason
    {
        return match ($type) {
            AgreementType::GoodsOnApproval => TransportReason::OnApproval,
            AgreementType::ConsignmentCallOffStock => TransportReason::ConsignmentDelivery,
            AgreementType::LoanForUse => TransportReason::Consignment,
        };
    }
}
