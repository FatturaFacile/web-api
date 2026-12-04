<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Infrastructure\Drivers;

use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Models\IoTGateway;

/**
 * OPC-UA: the part program, quantity and work order are written to the mapped nodes (Write service), the recipe parameters to the nodes named by
 * their key (`ns=2;s=Recipe.Feed`) or, when the key is a plain name, resolved by the edge collector against its tag database.
 */
final class OpcUaDriver extends AbstractProtocolDriver
{
    public function protocol(): ProtocolType
    {
        return ProtocolType::OPC_UA;
    }

    /**
     * @param  array<string, scalar|null>  $recipeParameters
     * @return array<string, mixed>
     */
    public function buildDownlinkPayload(IoTGateway $gateway, string $partProgramCode, float $targetQuantity, ?string $workOrderNumber, array $recipeParameters): array
    {
        $writes = [];
        $program = $this->node($gateway, 'part_program_recipe_node');
        $quantity = $this->node($gateway, 'target_quantity_node');
        $order = $this->node($gateway, 'work_order_number_node');

        if ($program !== null) {
            $writes[] = ['node_id' => $program, 'data_type' => 'String', 'value' => $partProgramCode];
        }

        if ($quantity !== null) {
            $writes[] = ['node_id' => $quantity, 'data_type' => 'Double', 'value' => $targetQuantity];
        }

        if ($order !== null && $workOrderNumber !== null) {
            $writes[] = ['node_id' => $order, 'data_type' => 'String', 'value' => $workOrderNumber];
        }

        foreach ($this->cleanParameters($recipeParameters) as $name => $value) {
            $isNode = preg_match('~^(ns=\d+;)?[si]=\S+$~', (string) $name) === 1;
            $writes[] = ['node_id' => $isNode ? (string) $name : null, 'name' => (string) $name, 'data_type' => is_numeric($value) ? 'Double' : 'String', 'value' => is_numeric($value) ? (float) $value : $value];
        }

        return ['kind' => 'opcua.write', 'endpoint' => $gateway->endpoint_url_or_topic, 'writes' => $writes];
    }
}
