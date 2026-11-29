<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Services;

use Modules\PoolWellness\Domain\Enums\ComplianceStatus;
use Modules\PoolWellness\Domain\Enums\CorrectiveAction;
use Modules\PoolWellness\Domain\Enums\DisinfectionSystem;
use Modules\PoolWellness\Domain\Enums\StandardProfile;
use Modules\PoolWellness\Domain\Enums\WaterBalanceState;

/**
 * Judges the readings of a water sample against the limits of a normative profile (UNI 10637 class A / B / C, SIA 385/9 or none for a private
 * pool) and writes the corrective actions the technician has to take: breakpoint chlorination when the combined chlorine is too high, partial
 * dilution when the cyanuric acid is too high, pH and chlorine corrections, probe checks, closing the pool to bathers when the water is critical.
 *
 * A parameter is COMPLIANT inside its min / max limits, a WARNING outside them and NON_COMPLIANT_CRITICAL beyond its critical limits; the sample
 * has the status of its worst parameter.
 *
 * @phpstan-type Range array{min: float|null, max: float|null, ideal_min: float|null, ideal_max: float|null, critical_min: float|null, critical_max: float|null}
 */
final class ComplianceEvaluator
{
    private const array UNITS = [
        'ph' => '',
        'free_chlorine_mg_l' => 'mg/L',
        'combined_chlorine_mg_l' => 'mg/L',
        'cyanuric_acid_mg_l' => 'mg/L',
        'total_alkalinity_tac_mg_l' => 'mg/L',
        'calcium_hardness_th_mg_l' => 'mg/L',
        'redox_potential_mv' => 'mV',
        'salinity_g_l' => 'g/L',
        'water_temperature_celsius' => '°C',
    ];

    public function __construct(private readonly float $breakpointFactor = 10.0) {}

    /**
     * @param  array<string, float|null>  $readings  normalised readings including the combined chlorine
     * @param  array<string, Range>  $ranges  limits of the profile per parameter key
     * @return array{status: ComplianceStatus, parameters: list<array<string, mixed>>, corrective_actions: list<array{code: string, severity: string, params: array<string, mixed>}>}
     */
    public function evaluate(
        array $readings,
        array $ranges,
        StandardProfile $profile,
        ?DisinfectionSystem $system = null,
        ?WaterBalanceState $balance = null,
    ): array {
        $parameters = [];
        $status = ComplianceStatus::COMPLIANT;

        foreach (self::UNITS as $key => $unit) {
            $value = $readings[$key] ?? null;
            $range = $ranges[$key] ?? null;

            if ($value === null || $range === null || ! $this->applies($key, $system)) {
                continue;
            }

            $parameterStatus = $this->statusOf($value, $range);
            $status = $this->worst($status, $parameterStatus);
            $parameters[] = [
                'key' => $key,
                'value' => $value,
                'unit' => $unit,
                'status' => $parameterStatus->value,
                'min' => $range['min'],
                'max' => $range['max'],
                'ideal_min' => $range['ideal_min'],
                'ideal_max' => $range['ideal_max'],
            ];
        }

        $byKey = [];

        foreach ($parameters as $parameter) {
            $byKey[(string) $parameter['key']] = $parameter;
        }

        $actions = $this->actions($readings, $ranges, $byKey, $profile, $status, $balance);

        return ['status' => $status, 'parameters' => $parameters, 'corrective_actions' => $actions];
    }

    /**
     * @param  Range  $range
     */
    public function statusOf(float $value, array $range): ComplianceStatus
    {
        if (($range['critical_min'] !== null && $value < $range['critical_min']) || ($range['critical_max'] !== null && $value > $range['critical_max'])) {
            return ComplianceStatus::NON_COMPLIANT_CRITICAL;
        }

        if (($range['min'] !== null && $value < $range['min']) || ($range['max'] !== null && $value > $range['max'])) {
            return ComplianceStatus::WARNING;
        }

        return ComplianceStatus::COMPLIANT;
    }

    public function worst(ComplianceStatus $a, ComplianceStatus $b): ComplianceStatus
    {
        $rank = [ComplianceStatus::COMPLIANT->value => 0, ComplianceStatus::WARNING->value => 1, ComplianceStatus::NON_COMPLIANT_CRITICAL->value => 2];

        return $rank[$b->value] > $rank[$a->value] ? $b : $a;
    }

    private function applies(string $key, ?DisinfectionSystem $system): bool
    {
        if ($key === 'salinity_g_l') {
            return $system === DisinfectionSystem::SALT_ELECTROLYSIS;
        }

        if (in_array($key, ['free_chlorine_mg_l', 'combined_chlorine_mg_l'], true)) {
            return ! in_array($system, [DisinfectionSystem::ACTIVE_OXYGEN, DisinfectionSystem::BROMINE], true);
        }

        return true;
    }

    /**
     * @param  array<string, float|null>  $readings
     * @param  array<string, Range>  $ranges
     * @param  array<string, array<string, mixed>>  $byKey
     * @return list<array{code: string, severity: string, params: array<string, mixed>}>
     */
    private function actions(array $readings, array $ranges, array $byKey, StandardProfile $profile, ComplianceStatus $overall, ?WaterBalanceState $balance): array
    {
        $actions = [];
        $add = function (CorrectiveAction $code, string $parameter, array $params) use (&$actions, $byKey): void {
            $actions[] = ['code' => $code->value, 'severity' => ($byKey[$parameter]['status'] ?? '') === ComplianceStatus::NON_COMPLIANT_CRITICAL->value ? 'CRITICAL' : 'WARNING', 'params' => $params];
        };
        $isOut = static fn (string $key): bool => isset($byKey[$key]) && $byKey[$key]['status'] !== ComplianceStatus::COMPLIANT->value;
        $below = static fn (string $key): bool => $isOut($key) && $byKey[$key]['min'] !== null && (float) $byKey[$key]['value'] < (float) $byKey[$key]['min'];
        $above = static fn (string $key): bool => $isOut($key) && $byKey[$key]['max'] !== null && (float) $byKey[$key]['value'] > (float) $byKey[$key]['max'];
        $mid = static function (string $key) use ($ranges): ?float {
            $range = $ranges[$key] ?? null;

            return $range !== null && $range['ideal_min'] !== null && $range['ideal_max'] !== null ? round(($range['ideal_min'] + $range['ideal_max']) / 2, 2) : null;
        };

        if ($isOut('combined_chlorine_mg_l') && $above('combined_chlorine_mg_l')) {
            $combined = (float) $byKey['combined_chlorine_mg_l']['value'];
            $add(CorrectiveAction::BREAKPOINT_CHLORINATION, 'combined_chlorine_mg_l', ['combined' => $combined, 'target_free' => round($combined * $this->breakpointFactor, 2)]);
        }

        if ($above('cyanuric_acid_mg_l')) {
            $cya = (float) $byKey['cyanuric_acid_mg_l']['value'];
            $limit = max(0.0, (float) $byKey['cyanuric_acid_mg_l']['max']);
            $add(CorrectiveAction::PARTIAL_WATER_DILUTION, 'cyanuric_acid_mg_l', ['cyanuric_acid' => $cya, 'limit' => $limit, 'percent' => (int) min(100, ceil(($cya - $limit) / $cya * 100))]);
        }

        if ($above('ph')) {
            $add(CorrectiveAction::ADJUST_PH_DOWN, 'ph', ['ph' => $readings['ph'], 'target' => $mid('ph')]);
        } elseif ($below('ph')) {
            $add(CorrectiveAction::ADJUST_PH_UP, 'ph', ['ph' => $readings['ph'], 'target' => $mid('ph')]);
        }

        if ($below('free_chlorine_mg_l')) {
            $add(CorrectiveAction::RAISE_FREE_CHLORINE, 'free_chlorine_mg_l', ['free_chlorine' => $readings['free_chlorine_mg_l'], 'target' => $mid('free_chlorine_mg_l')]);
        } elseif ($above('free_chlorine_mg_l')) {
            $add(CorrectiveAction::WAIT_FREE_CHLORINE_DROP, 'free_chlorine_mg_l', ['free_chlorine' => $readings['free_chlorine_mg_l'], 'max' => $byKey['free_chlorine_mg_l']['max']]);
        }

        if ($below('total_alkalinity_tac_mg_l')) {
            $add(CorrectiveAction::RAISE_TAC, 'total_alkalinity_tac_mg_l', ['tac' => $readings['total_alkalinity_tac_mg_l'], 'target' => $mid('total_alkalinity_tac_mg_l')]);
        }

        if ($below('calcium_hardness_th_mg_l')) {
            $add(CorrectiveAction::RAISE_CALCIUM, 'calcium_hardness_th_mg_l', ['calcium' => $readings['calcium_hardness_th_mg_l'], 'target' => $mid('calcium_hardness_th_mg_l')]);
        } elseif ($above('calcium_hardness_th_mg_l')) {
            $add(CorrectiveAction::DILUTE_FOR_CALCIUM, 'calcium_hardness_th_mg_l', ['calcium' => $readings['calcium_hardness_th_mg_l'], 'max' => $byKey['calcium_hardness_th_mg_l']['max']]);
        }

        if ($below('redox_potential_mv')) {
            $add(CorrectiveAction::CHECK_REDOX_PROBE, 'redox_potential_mv', ['redox' => $readings['redox_potential_mv'], 'min' => $byKey['redox_potential_mv']['min']]);
        }

        if ($isOut('salinity_g_l')) {
            $add(CorrectiveAction::CHECK_SALINITY, 'salinity_g_l', ['salinity' => $readings['salinity_g_l']]);
        }

        if ($above('water_temperature_celsius')) {
            $add(CorrectiveAction::CHECK_TEMPERATURE, 'water_temperature_celsius', ['temperature' => $readings['water_temperature_celsius'], 'max' => $byKey['water_temperature_celsius']['max']]);
        }

        if ($balance === WaterBalanceState::CORROSIVE) {
            $actions[] = ['code' => CorrectiveAction::CORROSIVE_WATER_ADJUST->value, 'severity' => 'WARNING', 'params' => []];
        } elseif ($balance === WaterBalanceState::SCALE_FORMING) {
            $actions[] = ['code' => CorrectiveAction::SCALE_WATER_ADJUST->value, 'severity' => 'WARNING', 'params' => []];
        }

        if ($overall === ComplianceStatus::NON_COMPLIANT_CRITICAL && $profile !== StandardProfile::NONE_PRIVATE) {
            array_unshift($actions, ['code' => CorrectiveAction::CLOSE_TO_BATHERS->value, 'severity' => 'CRITICAL', 'params' => []]);
        }

        return $actions;
    }
}
