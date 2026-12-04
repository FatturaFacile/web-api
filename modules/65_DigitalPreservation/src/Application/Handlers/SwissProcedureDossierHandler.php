<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Carbon;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\DigitalPreservation\Domain\Enums\AuditAction;
use Modules\DigitalPreservation\Domain\Enums\DossierStatus;
use Modules\DigitalPreservation\Domain\Exceptions\PreservationException;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationProcedureDossier;
use Modules\DigitalPreservation\Infrastructure\Services\PreservationAuditLogger;

/**
 * Versioned procedure documentation dossier (Verfahrensdokumentation) of the Swiss GeBüV: register a draft version,
 * approve it (the previous approved version is superseded) and resolve the version in force.
 */
final readonly class SwissProcedureDossierHandler
{
    public function __construct(private TenantContext $tenantContext, private PreservationAuditLogger $audit) {}

    /**
     * The approved version in force today, or null.
     */
    public function active(): ?PreservationProcedureDossier
    {
        return PreservationProcedureDossier::where('status', DossierStatus::Approved->value)
            ->whereDate('valid_from', '<=', now()->toDateString())
            ->orderByDesc('version')
            ->first();
    }

    /**
     * @return IlluminateSupportCollection<int, PreservationProcedureDossier>
     */
    public function history(): Collection
    {
        return PreservationProcedureDossier::orderByDesc('version')->get();
    }

    /**
     * @param  array{title: string, organisation_description: string, responsibilities: string, process_description: string, technical_description: string, security_measures: string, periodic_check_policy: string, valid_from: string}  $data
     */
    public function register(array $data): PreservationProcedureDossier
    {
        $tenantId = (string) $this->tenantContext->getTenantId();

        return DB::transaction(function () use ($data, $tenantId): PreservationProcedureDossier {
            $dossier = new PreservationProcedureDossier($data + ['status' => DossierStatus::Draft, 'content_sha256' => '']);
            $dossier->tenant_id = $tenantId;
            $dossier->version = ((int) PreservationProcedureDossier::max('version')) + 1;
            $dossier->valid_from = Carbon::parse($data['valid_from']);
            $dossier->content_sha256 = $dossier->computeContentHash();
            $dossier->save();

            return $dossier;
        });
    }

    /**
     * @throws PreservationException when the dossier is not a draft
     */
    public function approve(string $id, ?string $actorId): PreservationProcedureDossier
    {
        $dossier = PreservationProcedureDossier::findOrFail($id);

        if ($dossier->status !== DossierStatus::Draft) {
            throw new PreservationException('Only a draft procedure dossier can be approved.');
        }

        DB::transaction(function () use ($dossier, $actorId): void {
            foreach (PreservationProcedureDossier::where('status', DossierStatus::Approved->value)->get() as $previous) {
                $previous->status = DossierStatus::Superseded;
                $previous->save();
            }

            $dossier->status = DossierStatus::Approved;
            $dossier->approved_by = $actorId;
            $dossier->approved_at = now();
            $dossier->save();
        });

        $this->audit->record(AuditAction::DossierApproved, null, null, ['version' => $dossier->version, 'valid_from' => $dossier->valid_from->toDateString()], $dossier->content_sha256, $dossier->tenant_id);

        return $dossier->refresh();
    }
}
