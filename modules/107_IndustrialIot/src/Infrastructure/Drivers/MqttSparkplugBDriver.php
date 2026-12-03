<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Infrastructure\Drivers;

use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Domain\Exceptions\IndustrialIotException;
use Modules\IndustrialIot\Models\IoTGateway;

/**
 * MQTT Sparkplug B: the endpoint is the topic namespace `spBv1.0/<group>/<message type>/<edge node>[/<device>]` (optionally behind a broker URL). The
 * command is a DCMD (device) or NCMD (edge node) payload whose metrics carry the part program, quantity, work order and recipe parameters.
 */
final class MqttSparkplugBDriver extends AbstractProtocolDriver
{
    public function protocol(): ProtocolType
    {
        return ProtocolType::MQTT_SPARKPLUG_B;
    }

    /**
     * @param  array<string, scalar|null>  $recipeParameters
     * @return array<string, mixed>
     */
    public function buildDownlinkPayload(IoTGateway $gateway, string $partProgramCode, float $targetQuantity, ?string $workOrderNumber, array $recipeParameters): array
    {
        $metrics = [];
        $program = $this->node($gateway, 'part_program_recipe_node');
        $quantity = $this->node($gateway, 'target_quantity_node');
        $order = $this->node($gateway, 'work_order_number_node');

        if ($program !== null) {
            $metrics[] = ['name' => $program, 'datatype' => 'String', 'value' => $partProgramCode];
        }

        if ($quantity !== null) {
            $metrics[] = ['name' => $quantity, 'datatype' => 'Double', 'value' => $targetQuantity];
        }

        if ($order !== null && $workOrderNumber !== null) {
            $metrics[] = ['name' => $order, 'datatype' => 'String', 'value' => $workOrderNumber];
        }

        foreach ($this->cleanParameters($recipeParameters) as $name => $value) {
            $metrics[] = ['name' => 'Recipe/'.$name, 'datatype' => is_numeric($value) ? 'Double' : 'String', 'value' => is_numeric($value) ? (float) $value : $value];
        }

        return ['kind' => 'sparkplug.cmd', 'topic' => $this->commandTopic($gateway), 'timestamp_ms' => (int) round(microtime(true) * 1000), 'metrics' => $metrics];
    }

    public function commandTopic(IoTGateway $gateway): string
    {
        $path = preg_replace('~^mqtts?://[^/]+/~i', '', $gateway->endpoint_url_or_topic) ?? '';
        $parts = explode('/', $path);

        // spBv1.0 / group / type / edge node / [device]
        if (count($parts) < 4 || $parts[0] !== 'spBv1.0') {
            throw IndustrialIotException::because('sparkplug_topic_invalid', ['endpoint' => $gateway->endpoint_url_or_topic]);
        }

        [, $group, , $edgeNode] = $parts;
        $device = $parts[4] ?? null;

        return $device === null ? sprintf('spBv1.0/%s/NCMD/%s', $group, $edgeNode) : sprintf('spBv1.0/%s/DCMD/%s/%s', $group, $edgeNode, $device);
    }
}
