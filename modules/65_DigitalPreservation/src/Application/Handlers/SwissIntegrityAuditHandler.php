<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Application\Handlers;

use Modules\DigitalPreservation\Domain\Enums\PeriodicCheckType;
use Modules\DigitalPreservation\Domain\Exceptions\PreservationException;
use Modules\DigitalPreservation\Domain\ValueObjects\SwissGebuevRules;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatch;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationPeriodicCheck;
use Modules\DigitalPreservation\Infrastructure\Services\PreservationIntegrityVerifier;
use Modules\DigitalPreservation\Infrastructure\Services\SwissGebuevManifestBuilder;
use Modules\DigitalPreservation\Infrastructure\Services\SwissPeriodicCheckService;

/**
 * Swiss GeBüV compliance of a batch: runs the periodic availability/readability/integrity checks and builds the integrity
 * audit report (retention, procedure documentation, check history, live verification, manifest hash).
 */
final readonly class SwissIntegrityAuditHandler
{
    public function __construct(
        private SwissPeriodicCheckService $checks,
        private PreservationIntegrityVerifier $verifier,
        private SwissGebuevManifestBuilder $manifest,
        private SwissProcedureDossierHandler $dossiers,
    ) {}

    /**
     * @return list<PreservationPeriodicCheck>
     *
     * @throws PreservationException when the batch is not sealed or the Swiss rules do not apply
     */
    public function runChecks(string $batchId, ?string $actorId): array
    {
        return $this->checks->run($this->swissBatch($batchId), $actorId);
    }

    /**
     * @return list<PreservationPeriodicCheck>
     */
    public function history(string $batchId): array
    {
        $batch = PreservationBatch::findOrFail($batchId);

        return PreservationPeriodicCheck::where('preservation_batch_id', $batch->id)->orderByDesc('performed_at')->orderByDesc('created_at')->get()->all();
    }

    /**
     * @return array<string, mixed>
     *
     * @throws PreservationException when the batch is not sealed or the Swiss rules do not apply
     */
    public function report(string $batchId): array
    {
        $batch = $this->swissBatch($batchId);
        $rules = new SwissGebuevRules((int) config('digital_preservation.swiss.check_interval_days', 365));
        $dossier = $this->dossiers->active();
        $verification = $this->verifier->verifyBatch($batch, false);
        $manifest = $this->manifest->build($batch);

        $retentionFloor = $rules->retentionUntil($batch->period_to);
        $retentionOk = $batch->retention_until !== null && $batch->retention_until->toDateString() >= $retentionFloor->toDateString();

        $periodic = [];

        foreach (PeriodicCheckType::cases() as $type) {
            $last = PreservationPeriodicCheck::where('preservation_batch_id', $batch->id)->where('check_type', $type->value)->orderByDesc('performed_at')->orderByDesc('created_at')->first();
            $periodic[$type->value] = [
                'last_performed_at' => $last?->performed_at->toIso8601String(), 'last_passed' => $last?->passed,
                'due' => $rules->isCheckDue($last?->performed_at),
            ];
        }

        $periodicOk = collect($periodic)->every(static fn (array $c): bool => $c['last_passed'] === true && $c['due'] === false);
        $dossierOk = $dossier !== null;

        return [
            'batch_number' => $batch->batch_number,
            'jurisdiction' => $batch->jurisdiction->value,
            'compliant' => $verification['ok'] && $retentionOk && $dossierOk && $periodicOk,
            'retention' => ['ok' => $retentionOk, 'retention_until' => $batch->retention_until?->toDateString(), 'minimum_until' => $retentionFloor->toDateString(), 'years' => SwissGebuevRules::RetentionYears],
            'procedure_documentation' => ['ok' => $dossierOk, 'version' => $dossier?->version, 'content_sha256' => $dossier?->content_sha256],
            'periodic_checks' => ['ok' => $periodicOk, 'interval_days' => $rules->checkIntervalDays] + $periodic,
            'verification' => $verification,
            'manifest_sha256' => hash('sha256', (string) json_encode($manifest, JSON_UNESCAPED_SLASHES | JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR)),
            'generated_at' => now()->toIso8601String(),
        ];
    }

    /**
     * @return array<string, mixed>
     *
     * @throws PreservationException
     */
    public function manifest(string $batchId): array
    {
        return $this->manifest->build($this->swissBatch($batchId));
    }

    private function swissBatch(string $batchId): PreservationBatch
    {
        $batch = PreservationBatch::findOrFail($batchId);

        if (! $batch->jurisdiction->appliesSwitzerland()) {
            throw new PreservationException('The Swiss GeBüV rule set does not apply to an Italian-only batch.');
        }

        if (! $batch->status->isFrozen()) {
            throw new PreservationException('Only a sealed batch can be checked and audited.');
        }

        return $batch;
    }
}
