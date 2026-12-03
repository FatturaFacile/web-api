<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Enums;

use Modules\QualityInspection\Domain\Enums\Concerns\HasValues;

/**
 * Point of the flow where a control plan fires: goods receipt (Mod 047), routing operation or final output (Mod 064), pre-shipment (Mod 056).
 */
enum TriggerStage: string
{
    use HasValues;

    case INBOUND_GOODS_RECEIPT = 'inbound_goods_receipt';
    case IN_PROCESS_ROUTING_OPERATION = 'in_process_routing_operation';
    case FINAL_PRODUCTION_OUTPUT = 'final_production_output';
    case PRE_SHIPMENT = 'pre_shipment';
}
