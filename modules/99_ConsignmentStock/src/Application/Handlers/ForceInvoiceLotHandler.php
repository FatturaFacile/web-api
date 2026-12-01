<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Handlers;

use Modules\ConsignmentStock\Application\Services\ConsumptionPoster;
use Modules\ConsignmentStock\Domain\Enums\DeclarationType;
use Modules\ConsignmentStock\Domain\Enums\LotStatus;
use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;
use Modules\ConsignmentStock\Domain\ValueObjects\Allocation;
use Modules\ConsignmentStock\Models\ConsignmentConsumptionDeclaration;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;

/** Invoices at once everything that is still open on a lot position (the "Force invoice" action of the traffic-light monitor). */
final class ForceInvoiceLotHandler
{
    public function __construct(private readonly ConsumptionPoster $poster) {}

    public function handle(string $lotId, ?string $userId): ConsignmentConsumptionDeclaration
    {
        $lot = ConsignmentStockLotPosition::query()->with('agreement')->findOrFail($lotId);

        if (! in_array($lot->status->value, LotStatus::openValues(), true) || $lot->remaining_open_qty_at_partner <= 0.0) {
            throw ConsignmentRuleViolation::because('LOT_NOT_OPEN');
        }

        $expired = $lot->statutory_1year_deadline_date->lte(now()->startOfDay());

        return $this->poster->post(
            $lot->agreement,
            [new Allocation((string) $lot->id, $lot->product_id, $lot->remaining_open_qty_at_partner, $lot->agreed_unit_price_at_delivery, $lot->tax_rate, $lot->source_ddt_number, $lot->source_ddt_date?->toDateString(), $lot->batch_or_serial_number)],
            $expired ? DeclarationType::ExpiryAutoInvoice : DeclarationType::PeriodicDeclaration,
            now()->toDateString(),
            null,
            $userId,
            expireLots: $expired,
        );
    }
}
