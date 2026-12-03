<?php

declare(strict_types=1);

namespace Modules\Quality\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\Quality\Models\QmsNonconformity;
use Modules\Quality\Models\QmsRcaAnalysis;
use Modules\Quality\Support\RcaContent;

/**
 * Root cause analyses of a non-conformity: any number of 5 Whys, Ishikawa and 8D documents. Concluding an analysis
 * stores the identified root cause and copies it to the non-conformity when that has none yet (the closure of a major
 * or critical non-conformity needs a root cause).
 */
final readonly class RcaService
{
    public function __construct(private QualityLedger $ledger, private NonconformityService $nonconformities, private NonconformityTimeline $timeline) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(QmsNonconformity $nonconformity, array $data, ?string $actorId): QmsRcaAnalysis
    {
        $this->assertOpen($nonconformity);

        return DB::transaction(function () use ($nonconformity, $data, $actorId): QmsRcaAnalysis {
            $analysis = QmsRcaAnalysis::create([
                'tenant_id' => $nonconformity->tenant_id,
                'nonconformity_id' => $nonconformity->id,
                'method' => $data['method'],
                'problem_statement' => $data['problem_statement'],
                'root_cause' => $data['root_cause'] ?? null,
                'verification_notes' => $data['verification_notes'] ?? null,
                'content' => RcaContent::normalise($data['method'], (array) ($data['content'] ?? [])),
                'status' => 'draft',
                'created_by' => $actorId !== null && Str::isUuid($actorId) ? $actorId : null,
            ]);

            $this->nonconformities->markRcaInProgress($nonconformity, $actorId);
            $this->ledger->record('QMS_RCA_OPENED', $analysis, ['method' => $analysis->method]);
            $this->timeline->record($nonconformity, 'rca_opened', $actorId, ['analysis_id' => $analysis->id, 'method' => $analysis->method]);

            return $analysis;
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(QmsRcaAnalysis $analysis, array $data, ?string $actorId): QmsRcaAnalysis
    {
        $this->assertEditable($analysis);

        DB::transaction(function () use ($analysis, $data, $actorId): void {
            $changes = array_intersect_key($data, array_flip(['problem_statement', 'root_cause', 'verification_notes']));
            if (isset($data['content'])) {
                $changes['content'] = RcaContent::normalise($analysis->method, (array) $data['content']);
            }

            $analysis->update($changes);
            $this->timeline->record($analysis->nonconformity, 'rca_updated', $actorId, ['analysis_id' => $analysis->id, 'method' => $analysis->method]);
        });

        return $analysis->refresh();
    }

    public function conclude(QmsRcaAnalysis $analysis, ?string $rootCause, ?string $actorId): QmsRcaAnalysis
    {
        $this->assertEditable($analysis);
        $conclusion = $rootCause ?? $analysis->root_cause;
        if (blank($conclusion)) {
            throw ValidationException::withMessages(['root_cause' => [__('quality_ncr.errors.root_cause_required')]]);
        }

        DB::transaction(function () use ($analysis, $conclusion, $actorId): void {
            $analysis->update(['status' => 'concluded', 'root_cause' => $conclusion, 'concluded_at' => now()]);

            $nonconformity = $analysis->nonconformity;
            if ($nonconformity !== null && blank($nonconformity->root_cause)) {
                $nonconformity->update(['root_cause' => $conclusion]);
            }

            $this->ledger->record('QMS_RCA_CONCLUDED', $analysis, ['method' => $analysis->method]);
            $this->timeline->record($nonconformity, 'rca_concluded', $actorId, ['analysis_id' => $analysis->id, 'method' => $analysis->method]);
        });

        return $analysis->refresh();
    }

    public function delete(QmsRcaAnalysis $analysis, ?string $actorId): void
    {
        $this->assertEditable($analysis);

        DB::transaction(function () use ($analysis, $actorId): void {
            $referenced = DB::table('qms_capa_actions')->where('root_cause_analysis_id', $analysis->id)->whereNull('deleted_at')->exists();
            if ($referenced) {
                throw ValidationException::withMessages(['id' => [__('quality_ncr.errors.analysis_in_use')]]);
            }

            $analysis->delete();
            $this->timeline->record($analysis->nonconformity, 'rca_deleted', $actorId, ['analysis_id' => $analysis->id, 'method' => $analysis->method]);
        });
    }

    private function assertOpen(QmsNonconformity $nonconformity): void
    {
        if (! $nonconformity->isOpen()) {
            throw ValidationException::withMessages(['status' => [__('quality_errors.nonconformity.locked', ['status' => $nonconformity->status])]]);
        }
    }

    private function assertEditable(QmsRcaAnalysis $analysis): void
    {
        $nonconformity = $analysis->nonconformity;
        if ($nonconformity !== null) {
            $this->assertOpen($nonconformity);
        }
    }
}
