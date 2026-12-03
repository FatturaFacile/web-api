<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Infrastructure\Drivers;

use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Models\IoTGateway;

/**
 * MTConnect: the agent is read-only by specification, so the command is an Interfaces-style request (`LoadProgram`) posted to the agent adapter
 * endpoint of the shop floor, carrying the part program, quantity, work order and recipe parameters keyed by data item id.
 */
final class MtConnectDriver extends AbstractProtocolDriver
{
    public function protocol(): ProtocolType
    {
        return ProtocolType::MTCONNECT;
    }

    /**
     * @param  array<string, scalar|null>  $recipeParameters
     * @return array<string, mixed>
     */
    public function buildDownlinkPayload(IoTGateway $gateway, string $partProgramCode, float $targetQuantity, ?string $workOrderNumber, array $recipeParameters): array
    {
        return [
            'kind' => 'mtconnect.request',
            'method' => 'POST',
            'url' => rtrim($gateway->endpoint_url_or_topic, '/').'/interfaces/request',
            'body' => [
                'request' => 'LoadProgram',
                'program' => $partProgramCode,
                'quantity' => $targetQuantity,
                'work_order' => $workOrderNumber,
                'data_items' => [
                    'program' => $this->node($gateway, 'part_program_recipe_node'),
                    'quantity' => $this->node($gateway, 'target_quantity_node'),
                    'work_order' => $this->node($gateway, 'work_order_number_node'),
                ],
                'parameters' => $this->cleanParameters($recipeParameters),
            ],
        ];
    }
}
