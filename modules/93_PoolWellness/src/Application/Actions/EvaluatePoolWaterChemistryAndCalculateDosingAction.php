<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Actions;

use Modules\PoolWellness\Application\Commands\EvaluateWaterChemistryCommand;
use Modules\PoolWellness\Application\Services\DosingRuleResolver;
use Modules\PoolWellness\Application\Services\ReadingNormalizer;
use Modules\PoolWellness\Application\Services\StandardCatalog;
use Modules\PoolWellness\Domain\Enums\DisinfectionSystem;
use Modules\PoolWellness\Domain\Enums\StandardProfile;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;
use Modules\PoolWellness\Domain\Services\ComplianceEvaluator;
use Modules\PoolWellness\Domain\Services\DosingCalculator;
use Modules\PoolWellness\Domain\Services\LangelierSaturationCalculator;
use Modules\PoolWellness\Domain\Services\TdsEstimator;
use Modules\PoolWellness\Domain\ValueObjects\LangelierResult;
use Modules\PoolWellness\Models\Installation;

/**
 * Evaluates a water sample in one pass: the Langelier Saturation Index (with the TDS estimated when it was not measured), the evaluation against the
 * normative profile of the installation (UNI 10637 A / B / C, SIA 385/9), the corrective actions and the exact chemical dosing on the volume of the
 * pool (grams / kilograms or milliliters / liters). Stateless: nothing is stored here, see RecordWaterChemistryLogAction.
 */
final class EvaluatePoolWaterChemistryAndCalculateDosingAction
{
    public function __construct(
        private readonly StandardCatalog $standards,
        private readonly ReadingNormalizer $normalizer,
        private readonly DosingRuleResolver $rules,
        private readonly LangelierSaturationCalculator $langelier,
        private readonly TdsEstimator $tds,
        private readonly ComplianceEvaluator $compliance,
        private readonly DosingCalculator $dosing,
    ) {}

    /**
     * @return array<string, mixed>
     *
     * @throws PoolWellnessException installation_not_found, volume_required
     */
    public function execute(EvaluateWaterChemistryCommand $command): array
    {
        $installation = $command->installationId === null
            ? null
            : (Installation::query()->find($command->installationId) ?? throw PoolWellnessException::because('installation_not_found', [], 404));

        $volume = $command->volumeCubicMeters ?? ($installation === null ? null : (float) $installation->volume_cubic_meters);

        if ($volume === null || $volume <= 0) {
            throw PoolWellnessException::because('volume_required');
        }

        $profile = StandardProfile::tryFrom((string) $command->standardProfile) ?? $installation?->standard_profile ?? StandardProfile::NONE_PRIVATE;
        $system = DisinfectionSystem::tryFrom((string) $command->disinfectionSystem) ?? $installation?->disinfection_system;
        $readings = $this->normalizer->normalise($command->readings);

        if ($readings['water_temperature_celsius'] === null && $installation !== null && $installation->target_water_temperature_celsius !== null) {
            $readings['water_temperature_celsius'] = (float) $installation->target_water_temperature_celsius;
        }

        [$lsi, $tdsEstimated, $readings] = $this->saturation($readings);
        $ranges = $this->standards->ranges($profile);
        $judgement = $this->compliance->evaluate($readings, $ranges, $profile, $system, $lsi?->state);
        $dosing = $this->dosing->calculate($volume, $readings, $ranges, $this->rules->specs(), $system, $command->treatments);

        return [
            'volume_cubic_meters' => round($volume, 2),
            'standard_profile' => $profile->value,
            'disinfection_system' => $system?->value,
            'readings' => $readings,
            'tds_estimated' => $tdsEstimated,
            'lsi' => $lsi === null ? null : $lsi->toArray(),
            'compliance' => ['status' => $judgement['status']->value, 'parameters' => $judgement['parameters']],
            'corrective_actions' => $judgement['corrective_actions'],
            'dosing' => $dosing,
        ];
    }

    /**
     * @param  array<string, float|null>  $readings
     * @return array{0: LangelierResult|null, 1: bool, 2: array<string, float|null>}
     */
    private function saturation(array $readings): array
    {
        $ph = $readings['ph'];
        $temperature = $readings['water_temperature_celsius'];
        $calcium = $readings['calcium_hardness_th_mg_l'];
        $alkalinity = $readings['total_alkalinity_tac_mg_l'];

        if ($ph === null || $temperature === null || $calcium === null || $alkalinity === null || $calcium <= 0 || $alkalinity <= 0) {
            return [null, false, $readings];
        }

        $estimated = $readings['tds_mg_l'] === null || $readings['tds_mg_l'] <= 0;

        if ($estimated) {
            $readings['tds_mg_l'] = $this->tds->estimate($readings);
        }

        return [$this->langelier->calculate($ph, $temperature, (float) $readings['tds_mg_l'], $calcium, $alkalinity), $estimated, $readings];
    }
}
