<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Handlers;

use App\Models\Product;
use DomainException;
use Illuminate\Support\Facades\DB;
use InvalidArgumentException;
use Modules\ConsignmentStock\Application\Commands\ReturnConsignmentGoodsCommand;
use Modules\ConsignmentStock\Application\Services\ConsignmentRegisterWriter;
use Modules\ConsignmentStock\Application\Services\LotLedger;
use Modules\ConsignmentStock\Domain\Enums\AgreementStatus;
use Modules\ConsignmentStock\Domain\Enums\RegisterMovementType;
use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;
use Modules\ConsignmentStock\Domain\Services\FifoAllocator;
use Modules\ConsignmentStock\Domain\ValueObjects\Allocation;
use Modules\ConsignmentStock\Domain\ValueObjects\LotBalance;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;
use Modules\Logistics\Enums\DeliveryNoteType;
use Modules\Logistics\Enums\TransportReason;
use Modules\Logistics\Services\DeliveryNoteService;

/**
 * Return of the goods that were not sold or approved: a return DDT moves them from the virtual warehouse to the main warehouse (outbound) or back to the
 * supplier (inbound), the open quantities of the lot positions drop and the movement is written to the Art. 50 register.
 */
final class ReturnGoodsHandler
{
    public function __construct(
        private readonly LotLedger $ledger,
        private readonly FifoAllocator $fifo,
        private readonly DeliveryNoteService $deliveryNotes,
        private readonly ConsignmentRegisterWriter $register,
    ) {}

    /**
     * @return array{delivery_note_id: string, ddt_number: string, lots: list<ConsignmentStockLotPosition>}
     */
    public function handle(ReturnConsignmentGoodsCommand $command): array
    {
        $agreement = ConsignmentAndApprovalStockAgreement::query()->findOrFail($command->agreementId);

        if ($agreement->status === AgreementStatus::Terminated && $this->ledger->openLots($agreement)->isEmpty()) {
            throw ConsignmentRuleViolation::because('AGREEMENT_NOT_ACTIVE');
        }

        if ($command->lines === []) {
            throw ConsignmentRuleViolation::because('NO_LINES');
        }

        $outbound = $agreement->direction->isOutbound();

        if ($outbound && $command->destinationWarehouseId === null) {
            throw ConsignmentRuleViolation::because('DESTINATION_WAREHOUSE_REQUIRED');
        }

        $allocations = $this->allocations($agreement, $command);

        try {
            return DB::transaction(fn (): array => $this->giveBack($agreement, $command, $allocations, $outbound));
        } catch (DomainException|InvalidArgumentException $exception) {
            throw ConsignmentRuleViolation::because('RETURN_REFUSED', ['reason' => $exception->getMessage()]);
        }
    }

    /**
     * @return list<Allocation>
     */
    private function allocations(ConsignmentAndApprovalStockAgreement $agreement, ReturnConsignmentGoodsCommand $command): array
    {
        $allocations = [];
        // Quantities already taken by earlier lines of the same request, so two lines cannot return the same goods twice.
        $taken = [];

        foreach ($command->lines as $line) {
            $quantity = round((float) $line['quantity'], 4);

            if (! empty($line['lot_position_id'])) {
                $lot = $this->ledger->openLots($agreement)->firstWhere('id', (string) $line['lot_position_id']);

                if ($lot === null) {
                    throw ConsignmentRuleViolation::because('LOT_NOT_OPEN', [], 404);
                }

                $free = round($lot->remaining_open_qty_at_partner - ($taken[$lot->id] ?? 0.0), 4);

                if ($quantity <= 0.0 || $quantity > $free + 0.00005) {
                    throw ConsignmentRuleViolation::because('INSUFFICIENT_OPEN_QUANTITY', ['requested' => $quantity, 'available' => $free]);
                }

                $taken[$lot->id] = ($taken[$lot->id] ?? 0.0) + $quantity;
                $allocations[] = new Allocation((string) $lot->id, $lot->product_id, $quantity, $lot->agreed_unit_price_at_delivery, $lot->tax_rate, $lot->source_ddt_number, $lot->source_ddt_date?->toDateString(), $lot->batch_or_serial_number);

                continue;
            }

            if (empty($line['product_id'])) {
                throw ConsignmentRuleViolation::because('LINE_NEEDS_PRODUCT_OR_LOT');
            }

            $lots = $this->ledger->openLots($agreement, (string) $line['product_id']);
            $balances = array_values(array_filter(array_map(static function ($balance) use ($taken) {
                $left = round($balance->remainingQty - ($taken[$balance->lotId] ?? 0.0), 4);

                return $left > 0 ? new LotBalance($balance->lotId, $balance->productId, $balance->deliveryDate, $left, $balance->unitPrice, $balance->taxRate, $balance->ddtNumber, $balance->ddtDate, $balance->batchOrSerialNumber) : null;
            }, $this->ledger->balances($lots))));

            foreach ($this->fifo->allocate($balances, $quantity) as $allocation) {
                $taken[$allocation->lotId] = ($taken[$allocation->lotId] ?? 0.0) + $allocation->quantity;
                $allocations[] = $allocation;
            }
        }

        return $allocations;
    }

    /**
     * @param  list<Allocation>  $allocations
     * @return array{delivery_note_id: string, ddt_number: string, lots: list<ConsignmentStockLotPosition>}
     */
    private function giveBack(ConsignmentAndApprovalStockAgreement $agreement, ReturnConsignmentGoodsCommand $command, array $allocations, bool $outbound): array
    {
        $products = Product::query()->whereIn('id', array_unique(array_map(static fn (Allocation $a): string => $a->productId, $allocations)))->get()->keyBy('id');

        $note = $this->deliveryNotes->create([
            'type' => ($outbound ? DeliveryNoteType::CustomerConsignmentReturn : DeliveryNoteType::VendorConsignmentReturn)->value,
            'contact_id' => $agreement->partner_id,
            'origin_warehouse_id' => $agreement->virtual_logical_warehouse_id,
            'destination_warehouse_id' => $outbound ? $command->destinationWarehouseId : null,
            'transport_reason_code' => TransportReason::ConsignmentReturn->value,
            'show_prices' => false,
            'notes' => $command->notes,
        ], array_map(static fn (Allocation $a): array => [
            'product_id' => $a->productId,
            'description' => (string) ($products[$a->productId]->name ?? $a->productId),
            'quantity' => $a->quantity,
            'unit_price' => $a->unitPrice,
            'tax_rate' => $a->taxRate,
            'uom' => $products[$a->productId]->unit_measure ?? null,
            'batch_number' => $a->batchOrSerialNumber,
        ], $allocations));

        $note = $this->deliveryNotes->issue($note);
        $lots = [];

        foreach ($allocations as $allocation) {
            $lot = ConsignmentStockLotPosition::query()->findOrFail($allocation->lotId);
            $this->ledger->giveBack($lot, $allocation->quantity);

            $this->register->record($agreement, RegisterMovementType::Return, [
                'lot_position_id' => (string) $lot->id,
                'product_id' => $allocation->productId,
                'batch_or_serial_number' => $allocation->batchOrSerialNumber,
                'returned' => $allocation->quantity,
                'ddt_number' => (string) $note->ddt_number,
                'ddt_date' => $note->date->toDateString(),
            ]);

            $lots[(string) $lot->id] = $lot->refresh();
        }

        return ['delivery_note_id' => (string) $note->id, 'ddt_number' => (string) $note->ddt_number, 'lots' => array_values($lots)];
    }
}
