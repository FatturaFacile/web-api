<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use App\Actions\Sales\ConvertOrderToDeliveryNote;
use App\Exceptions\BusinessRuleException;
use App\Models\SalesOrder;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Services\OutboundIssuePreference;
use Modules\Inventory\Services\SalesOrderReservationService;
use Modules\Wms\Picking\Contracts\PickingShipmentGateway;
use Throwable;

/**
 * Issues the DDT of a packed order through the sales flow (ConvertOrderToDeliveryNote): it numbers the document, updates
 * the delivered quantities and the order status and issues the stock, which here leaves first from the staging bins
 * where the picked goods wait. The reservations behind the shipped lines are marked fulfilled.
 */
final readonly class DeliveryNotePickingShipmentGateway implements PickingShipmentGateway
{
    public function __construct(
        private ConvertOrderToDeliveryNote $deliveryNotes,
        private OutboundIssuePreference $preference,
        private SalesOrderReservationService $reservations,
    ) {}

    public function issue(string $salesOrderId, string $warehouseId, array $lines, array $stagingBinIds, array $transport, ?string $userId): array
    {
        return DB::transaction(function () use ($salesOrderId, $warehouseId, $lines, $stagingBinIds, $transport, $userId): array {
            $order = SalesOrder::query()->lockForUpdate()->findOrFail($salesOrderId);

            try {
                $note = $this->preference->during(
                    $warehouseId,
                    $stagingBinIds,
                    fn () => $this->deliveryNotes->execute($order, $lines, $transport, $userId),
                );
            } catch (BusinessRuleException $exception) {
                throw $exception;
            } catch (Throwable $exception) {
                throw new BusinessRuleException(__('wms_picking.errors.delivery_note_rejected', ['reason' => $exception->getMessage()]), previous: $exception);
            }

            $this->reservations->markFulfilled(array_keys($lines));

            return ['id' => (string) $note->id, 'number' => (string) $note->ddt_number];
        });
    }
}
