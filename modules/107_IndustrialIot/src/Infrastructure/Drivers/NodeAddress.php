<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Infrastructure\Drivers;

/**
 * Parser of the Modbus register notation used in the node mapping: `[hr:|ir:|coil:|di:]<address>[@<unit id>][:<type>]`.
 * A bare address of 40001-49999 is a holding register with the 4xxxx convention (offset removed).
 */
final class NodeAddress
{
    public static function isModbus(string $address): bool
    {
        return preg_match('~^((hr|ir|coil|di):)?\d{1,5}(@\d{1,3})?(:(u16|i16|u32|i32|f32|bool))?$~i', $address) === 1;
    }

    /**
     * @return array{area: string, address: int, unit_id: int, type: string|null}
     */
    public static function parseModbus(string $address): array
    {
        preg_match('~^(?:(hr|ir|coil|di):)?(\d{1,5})(?:@(\d{1,3}))?(?::(u16|i16|u32|i32|f32|bool))?$~i', $address, $m);

        $area = strtolower($m[1] ?? '');
        $number = (int) ($m[2] ?? 0);

        if ($area === '') {
            [$area, $number] = match (true) {
                $number >= 40001 && $number <= 49999 => ['hr', $number - 40001],
                $number >= 30001 && $number <= 39999 => ['ir', $number - 30001],
                $number >= 10001 && $number <= 19999 => ['di', $number - 10001],
                $number >= 1 && $number <= 9999 => ['coil', $number - 1],
                default => ['hr', $number],
            };
        }

        return [
            'area' => $area,
            'address' => $number,
            'unit_id' => (int) (($m[3] ?? '') !== '' ? $m[3] : 1),
            'type' => isset($m[4]) && $m[4] !== '' ? strtolower($m[4]) : null,
        ];
    }
}
