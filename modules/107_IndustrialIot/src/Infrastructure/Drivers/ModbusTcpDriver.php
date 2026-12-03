<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Infrastructure\Drivers;

use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Domain\Exceptions\IndustrialIotException;
use Modules\IndustrialIot\Models\IoTGateway;

/**
 * Modbus TCP: only numbers fit in registers, so the part program code must be numeric. The command is the register map the edge collector writes
 * with function code 16 (holding registers): program (32 bit), target quantity (32 bit float) and numeric recipe parameters addressed by register.
 */
final class ModbusTcpDriver extends AbstractProtocolDriver
{
    public function protocol(): ProtocolType
    {
        return ProtocolType::MODBUS_TCP;
    }

    /**
     * @param  array<string, scalar|null>  $recipeParameters
     * @return array<string, mixed>
     */
    public function buildDownlinkPayload(IoTGateway $gateway, string $partProgramCode, float $targetQuantity, ?string $workOrderNumber, array $recipeParameters): array
    {
        if (preg_match('~^\d{1,9}$~', $partProgramCode) !== 1) {
            throw IndustrialIotException::because('modbus_part_program_must_be_numeric', ['code' => $partProgramCode]);
        }

        $registers = [];
        $program = $this->node($gateway, 'part_program_recipe_node');
        $quantity = $this->node($gateway, 'target_quantity_node');

        if ($program !== null) {
            $registers[] = $this->register($program, 'u32', (int) $partProgramCode);
        }

        if ($quantity !== null) {
            $registers[] = $this->register($quantity, 'f32', $targetQuantity);
        }

        foreach ($this->cleanParameters($recipeParameters) as $address => $value) {
            if (! is_numeric($value) || ! NodeAddress::isModbus((string) $address)) {
                throw IndustrialIotException::because('modbus_parameter_not_a_register', ['parameter' => (string) $address]);
            }

            $registers[] = $this->register((string) $address, 'f32', (float) $value);
        }

        return ['kind' => 'modbus.write_registers', 'endpoint' => $gateway->endpoint_url_or_topic, 'function_code' => 16, 'registers' => $registers];
    }

    /**
     * @return array{address: int, unit_id: int, area: string, type: string, value: int|float}
     */
    private function register(string $mapping, string $type, int|float $value): array
    {
        $parsed = NodeAddress::parseModbus($mapping);

        return ['address' => $parsed['address'], 'unit_id' => $parsed['unit_id'], 'area' => $parsed['area'], 'type' => $parsed['type'] ?? $type, 'value' => $value];
    }
}
