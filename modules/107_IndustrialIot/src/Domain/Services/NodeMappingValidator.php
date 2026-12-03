<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Domain\Services;

use Modules\IndustrialIot\Domain\Enums\ProtocolType;

/**
 * Checks the node / topic / register mapping of a gateway against the addressing of its protocol and returns the problems as stable codes.
 */
final class NodeMappingValidator
{
    /** Keys a mapping may carry. */
    public const array KEYS = [
        'machine_state_node', 'good_parts_counter_node', 'scrap_counter_node', 'part_program_recipe_node', 'target_quantity_node',
        'work_order_number_node', 'active_power_kw_node', 'cumulative_energy_kwh_node', 'alarm_code_node',
    ];

    /** Keys the uplink cannot work without. */
    public const array REQUIRED = ['machine_state_node', 'good_parts_counter_node'];

    /**
     * @param  array<string, mixed>  $mappings
     * @return array<string, list<string>> problems per key (empty when valid)
     */
    public static function validate(ProtocolType $protocol, array $mappings): array
    {
        $errors = [];

        foreach (self::REQUIRED as $key) {
            if (! isset($mappings[$key]) || ! is_string($mappings[$key]) || trim($mappings[$key]) === '') {
                $errors[$key][] = 'required';
            }
        }

        foreach ($mappings as $key => $address) {
            if (! in_array($key, self::KEYS, true)) {
                $errors[(string) $key][] = 'unknown_key';

                continue;
            }

            if ($address === null || $address === '') {
                continue;
            }

            if (! is_string($address) || ! self::addressFits($protocol, $address)) {
                $errors[$key][] = 'invalid_format';
            }
        }

        $duplicates = array_filter(array_count_values(array_filter($mappings, static fn (mixed $v): bool => is_string($v) && $v !== '')), static fn (int $count): bool => $count > 1);
        foreach ($mappings as $key => $address) {
            if (is_string($address) && isset($duplicates[$address])) {
                $errors[(string) $key][] = 'duplicate';
            }
        }

        return $errors;
    }

    public static function addressFits(ProtocolType $protocol, string $address): bool
    {
        return match ($protocol) {
            // ns=2;s=Machine.State | ns=3;i=1042 | s=Tag | i=85
            ProtocolType::OPC_UA => (bool) preg_match('~^(ns=\d+;)?[si]=\S+$~', $address),
            // Sparkplug B metric name carried by a NDATA/DDATA topic: <metric>[/<sub>]
            ProtocolType::MQTT_SPARKPLUG_B => (bool) preg_match('~^[A-Za-z0-9_\-./ ]{1,200}$~', $address),
            // holding / input registers, coils, optional unit id: 40001 | hr:100 | ir:30010 | coil:5 | 40001@7 ; optional width / type suffix
            ProtocolType::MODBUS_TCP => (bool) preg_match('~^((hr|ir|coil|di):)?\d{1,5}(@\d{1,3})?(:(u16|i16|u32|i32|f32|bool))?$~i', $address),
            // data item id of the MTConnect agent: Xact, Sspeed, execution, part_count, ...
            ProtocolType::MTCONNECT => (bool) preg_match('~^[A-Za-z][A-Za-z0-9_:.\-]{0,120}$~', $address),
        };
    }
}
