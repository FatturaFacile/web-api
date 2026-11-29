<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use DateTimeImmutable;
use Illuminate\Support\Facades\DB;
use Modules\EquineVertical\Application\Commands\LogFarrierShoeingSessionCommand;
use Modules\EquineVertical\Application\Services\ExpenseRecorder;
use Modules\EquineVertical\Domain\Enums\ExpenseSource;
use Modules\EquineVertical\Domain\Enums\FarrierServiceType;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Domain\Services\FarrierCycleCalculator;
use Modules\EquineVertical\Models\FarrierLog;
use Modules\EquineVertical\Models\PatientDossier;

/**
 * Farrier sessions: the next visit date of the cycle (5 or 6 weeks by default) is written to the dossier and the fee is queued as an unbilled expense.
 */
final class FarrierHandler
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly FarrierCycleCalculator $cycle,
        private readonly ExpenseRecorder $expenses,
    ) {}

    /**
     * @throws EquineException dossier_not_found, invalid_interval
     */
    public function log(LogFarrierShoeingSessionCommand $command): FarrierLog
    {
        $type = FarrierServiceType::from($command->serviceType);
        $weeks = $command->intervalWeeks ?? $this->cycle->defaultWeeks($type);

        if ($weeks < (int) config('equine_vertical.farrier.min_interval_weeks') || $weeks > (int) config('equine_vertical.farrier.max_interval_weeks')) {
            throw EquineException::because('invalid_interval');
        }

        return DB::transaction(function () use ($command, $type, $weeks): FarrierLog {
            $dossier = PatientDossier::query()->whereKey($command->dossierId)->lockForUpdate()->first() ?? throw EquineException::because('dossier_not_found', [], 404);
            $performed = new DateTimeImmutable($command->performedOn);
            $next = $this->cycle->nextDue($performed, $weeks);
            $vat = $command->vatRate ?? $this->expenses->defaultVatRate($dossier->jurisdiction);

            $log = FarrierLog::query()->create([
                'tenant_id' => (string) $this->tenantContext->getTenantId(),
                'dossier_id' => (string) $dossier->id,
                'performed_on' => $performed->format('Y-m-d'),
                'service_type' => $type->value,
                'interval_weeks' => $weeks,
                'next_due_date' => $next->format('Y-m-d'),
                'farrier_name' => $command->farrierName,
                'notes' => $command->notes,
                'fee_net' => round($command->feeNet, 2),
                'vat_rate' => $vat,
            ]);

            // A back-dated entry never moves the cycle backwards.
            if ($dossier->next_farrier_due_date === null || $next->format('Y-m-d') >= $dossier->next_farrier_due_date->toDateString()) {
                $dossier->update(['next_farrier_due_date' => $next->format('Y-m-d')]);
            }

            $this->expenses->record($dossier, ExpenseSource::FARRIER, $type->value.' '.$performed->format('Y-m-d'), $performed->format('Y-m-d'), $command->feeNet, $vat, 'farrier_log', (string) $log->id);

            return $log->refresh();
        });
    }
}
