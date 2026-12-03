<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Services;

use App\Models\Product;
use DateTimeInterface;
use DomainException;
use Illuminate\Support\Facades\DB;
use Modules\ConsignmentStock\Domain\Enums\DeclarationStatus;
use Modules\ConsignmentStock\Domain\Enums\DeclarationType;
use Modules\ConsignmentStock\Domain\Enums\RegisterMovementType;
use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;
use Modules\ConsignmentStock\Domain\ValueObjects\Allocation;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentConsumptionDeclaration;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;
use Modules\Logistics\Services\WarehouseStockService;

/**
 * Posts a consumption of FIFO allocations: lowers the lot positions, discharges the virtual warehouse, generates the invoice (or the purchase order of a passive
 * consignment) citing the original DDT on every line, writes the register entries and stores the declaration. The caller owns the transaction.
 */
final class ConsumptionPoster
{
    public function __construct(
        private readonly LotLedger $ledger,
        private readonly WarehouseStockService $stock,
        private readonly ConsignmentDocumentGenerator $documents,
        private readonly ConsignmentRegisterWriter $register,
    ) {}

    /**
     * @param  list<Allocation>  $allocations
     * @param  bool  $expireLots  the deadline passed: the lots are closed as expired instead of consumed
     */
    public function post(
        ConsignmentAndApprovalStockAgreement $agreement,
        array $allocations,
        DeclarationType $type,
        DateTimeInterface|string $periodDate,
        ?string $notes,
        ?string $userId,
        bool $expireLots = false,
    ): ConsignmentConsumptionDeclaration {
        if ($allocations === []) {
            throw ConsignmentRuleViolation::because('NOTHING_CONSUMED');
        }

        return DB::transaction(function () use ($agreement, $allocations, $type, $periodDate, $notes, $userId, $expireLots): ConsignmentConsumptionDeclaration {
            $declaration = ConsignmentConsumptionDeclaration::create([
                'agreement_id' => $agreement->id,
                'declaration_type' => $type->value,
                'period_date' => $periodDate,
                'reported_by_user_id' => $userId,
                'consumed_lines_json' => [],
                'status' => DeclarationStatus::Draft->value,
                'notes' => $notes,
            ]);

            $lots = ConsignmentStockLotPosition::query()->whereIn('id', array_map(static fn (Allocation $a): string => $a->lotId, $allocations))->get()->keyBy('id');
            $products = Product::query()->whereIn('id', array_map(static fn (Allocation $a): string => $a->productId, $allocations))->get()->keyBy('id');

            foreach ($allocations as $allocation) {
                $lot = $lots[$allocation->lotId];

                if ($expireLots) {
                    $this->ledger->expire($lot);
                } else {
                    $this->ledger->consume($lot, $allocation->quantity);
                }

                $this->dischargeWarehouse($agreement, $allocation, (float) ($products[$allocation->productId]->cost_price ?? 0), (string) $declaration->id);
            }

            $document = $this->documents->generate($agreement, $allocations, $expireLots);
            $movement = $expireLots ? RegisterMovementType::ExpiryInvoice : RegisterMovementType::Consumption;

            foreach ($allocations as $allocation) {
                $this->register->record($agreement, $movement, [
                    'lot_position_id' => $allocation->lotId,
                    'product_id' => $allocation->productId,
                    'batch_or_serial_number' => $allocation->batchOrSerialNumber,
                    'unloaded' => $allocation->quantity,
                    'ddt_number' => $allocation->ddtNumber,
                    'ddt_date' => $allocation->ddtDate,
                    'invoice_id' => $document['type'] === 'sales_invoice' ? $document['id'] : null,
                    'invoice_reference' => $document['number'],
                ]);
            }

            $declaration->forceFill([
                'consumed_lines_json' => array_map(static fn (Allocation $a): array => $a->toArray() + ['product_id' => $a->productId], $allocations),
                'generated_invoice_or_self_invoice_id' => $document['id'],
                'generated_document_type' => $document['type'],
                'total_net' => $document['net'],
                'total_gross' => $document['gross'],
                'status' => DeclarationStatus::Posted->value,
            ])->save();

            return $declaration;
        });
    }

    private function dischargeWarehouse(ConsignmentAndApprovalStockAgreement $agreement, Allocation $allocation, float $unitCost, string $declarationId): void
    {
        if ($agreement->virtual_logical_warehouse_id === null) {
            return;
        }

        try {
            $this->stock->move(
                $allocation->productId,
                $agreement->virtual_logical_warehouse_id,
                null,
                $allocation->quantity,
                'consignment_stock_consumption',
                ConsignmentConsumptionDeclaration::class,
                $declarationId,
                unitCost: $unitCost,
            );
        } catch (DomainException $exception) {
            throw ConsignmentRuleViolation::because('STOCK_MOVEMENT_REFUSED', ['reason' => $exception->getMessage()]);
        }
    }
}
