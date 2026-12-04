<?php

declare(strict_types=1);

namespace Modules\Procurement\Services;

use Modules\MultiEchelonInventory\Contracts\PurchaseDraftGatewayInterface;
use Modules\Procurement\Contracts\ProcurementServiceInterface;
use Modules\Procurement\DTOs\CreatePurchaseRequisitionDTO;

/**
 * Procurement side of the inventory optimization "buy" decision (Mod 235): the suggested purchase quantities become a draft purchase requisition of the
 * current company, which then follows the usual approval and sourcing flow.
 */
final readonly class InventoryOptimizationPurchaseDraftAdapter implements PurchaseDraftGatewayInterface
{
    private const int DefaultLeadDays = 14;

    public function __construct(private ProcurementServiceInterface $procurement) {}

    public function createRequisitionDraft(string $title, array $lines, ?string $userId, ?string $notes = null): array
    {
        $requisition = $this->procurement->createRequisition(new CreatePurchaseRequisitionDTO(
            title: $title,
            requestorUserId: $userId,
            requiredByDate: now()->addDays(self::DefaultLeadDays)->toDateString(),
            lines: array_map(static fn (array $line): array => [
                'description' => $line['description'],
                'quantity_requested' => $line['quantity'],
                'uom' => 'PCE',
                'estimated_unit_price' => $line['estimated_unit_price'],
                'suggested_supplier_id' => $line['supplier_id'] ?? null,
            ], $lines),
            notes: $notes,
            userId: $userId,
        ));

        return ['id' => (string) $requisition->id, 'number' => (string) $requisition->requisition_number];
    }
}
