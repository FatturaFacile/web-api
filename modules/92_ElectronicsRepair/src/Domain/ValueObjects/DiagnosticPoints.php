<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\ValueObjects;

use Modules\ElectronicsRepair\Domain\Enums\CheckResult;

/**
 * The 20 functional test points of the intake and the post repair diagnostic checklist. The keys are stable: they name the translation
 * (repair.check.<key>) and the entries of the stored result map. The battery health percentage is a separate numeric field.
 */
final class DiagnosticPoints
{
    public const array KEYS = [
        'biometric', 'front_camera', 'rear_camera_main', 'rear_camera_secondary', 'earpiece', 'loudspeaker', 'microphones', 'charging_port',
        'wireless_charging', 'wifi', 'bluetooth', 'cellular_sim', 'proximity_sensor', 'lidar_gyroscope', 'true_tone', 'battery_health',
        'buttons', 'haptic', 'touchscreen', 'liquid_contact_indicator',
    ];

    /**
     * Keeps the known points with a valid result and drops everything else.
     *
     * @param  array<string, mixed>  $results
     * @return array<string, string>
     */
    public static function sanitize(array $results): array
    {
        $clean = [];

        foreach (self::KEYS as $key) {
            $value = $results[$key] ?? null;

            if (is_string($value) && CheckResult::tryFrom($value) !== null) {
                $clean[$key] = $value;
            }
        }

        return $clean;
    }

    /**
     * @param  array<string, mixed>  $results
     * @return list<string> the points that carry no answer yet
     */
    public static function missing(array $results): array
    {
        $answered = self::sanitize($results);

        return array_values(array_filter(self::KEYS, static fn (string $key): bool => ! isset($answered[$key])));
    }

    /**
     * @param  array<string, mixed>  $results
     */
    public static function isComplete(array $results): bool
    {
        return self::missing($results) === [];
    }

    /**
     * @param  array<string, mixed>  $results
     * @return list<string> the points that failed
     */
    public static function failed(array $results): array
    {
        return array_keys(array_filter(self::sanitize($results), static fn (string $value): bool => $value === CheckResult::FAIL->value));
    }
}
