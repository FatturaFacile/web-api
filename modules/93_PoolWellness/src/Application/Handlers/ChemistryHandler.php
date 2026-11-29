<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Handlers;

use Illuminate\Support\Carbon;
use Modules\PoolWellness\Application\Actions\EvaluatePoolWaterChemistryAndCalculateDosingAction;
use Modules\PoolWellness\Application\Commands\EvaluateWaterChemistryCommand;
use Modules\PoolWellness\Application\Services\ChemistryLogRecorder;
use Modules\PoolWellness\Domain\Enums\ReadingSource;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;
use Modules\PoolWellness\Domain\Services\PhotometerPayloadParser;
use Modules\PoolWellness\Models\WaterChemistryLog;

/**
 * Stores water samples: typed by the technician, imported from a digital photometer (PoolLab, Lovibond) or received from a dosing controller.
 */
final class ChemistryHandler
{
    public function __construct(
        private readonly EvaluatePoolWaterChemistryAndCalculateDosingAction $evaluation,
        private readonly ChemistryLogRecorder $logs,
        private readonly PhotometerPayloadParser $parser,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PoolWellnessException installation_not_found, volume_required
     */
    public function log(array $data, ?string $operatorId): WaterChemistryLog
    {
        $evaluation = $this->evaluation->execute(new EvaluateWaterChemistryCommand(
            (string) $data['installation_id'],
            isset($data['volume_cubic_meters']) ? (float) $data['volume_cubic_meters'] : null,
            $data['standard_profile'] ?? null,
            $data['disinfection_system'] ?? null,
            (array) $data['readings'],
            array_values((array) ($data['treatments'] ?? [])),
        ));

        return $this->logs->record(
            (string) $data['installation_id'],
            $evaluation,
            ReadingSource::from((string) $data['source']),
            empty($data['logged_at']) ? null : Carbon::parse((string) $data['logged_at']),
            $data['visit_id'] ?? null,
            $data['device_id'] ?? null,
            $data['notes'] ?? null,
            $operatorId,
        )->load('installation');
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PoolWellnessException unrecognized_payload, installation_not_found
     */
    public function ingest(array $data, ?string $operatorId): WaterChemistryLog
    {
        $parsed = $this->parser->parse((string) $data['device'], (array) $data['payload']);

        return $this->log([
            'installation_id' => $data['installation_id'],
            'readings' => $parsed['readings'],
            'source' => $data['device'] === 'CONTROLLER' ? ReadingSource::TELEMETRY->value : ReadingSource::PHOTOMETER->value,
            'device_id' => $data['device_id'] ?? $data['device'],
            'logged_at' => $parsed['measured_at'],
        ], $operatorId);
    }
}
