<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Arr;
use Modules\GrantsInnovation\Domain\Enums\DossierStatus;
use Modules\GrantsInnovation\Domain\Enums\EnergyTier;
use Modules\GrantsInnovation\Domain\Enums\GseStatus;
use Modules\GrantsInnovation\Domain\Enums\ProjectType;
use Modules\GrantsInnovation\Domain\Enums\PvTier;
use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;
use Modules\GrantsInnovation\Domain\Services\PillarEvaluator;
use Modules\GrantsInnovation\Domain\Services\Transition50Calculator;
use Modules\GrantsInnovation\Models\DeferredIncomeSchedule;
use Modules\GrantsInnovation\Models\F24CreditCeiling;
use Modules\GrantsInnovation\Models\InvoiceComplianceCheck;
use Modules\GrantsInnovation\Models\PurchaseOrderLink;
use Modules\GrantsInnovation\Models\Transition50Dossier;

/**
 * Transizione 5.0 dossiers: the calculator (energy class, ENEA photovoltaic bonus, credit by bracket), the GSE ex-ante / ex-post communications, the
 * interconnection and the auditor certification steps, the traffic light of the five pillars and the closure of the dossier.
 */
final class DossierService
{
    private const array FIELDS = [
        'fixed_asset_id', 'iot_device_id', 'investment_amount', 'pv_investment_amount', 'energy_reduction_facility_pct', 'energy_reduction_process_pct', 'energy_savings_tep',
        'pv_module_enea_registry_tier',
    ];

    public function __construct(
        private readonly ProjectService $projects,
        private readonly Transition50Calculator $calculator,
        private readonly PillarEvaluator $pillars,
        private readonly F24CeilingService $ceilings,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, Transition50Dossier>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = Transition50Dossier::query()->with('project')->orderByDesc('created_at');

        foreach (['project_id', 'status'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, (string) $filters[$column]);
            }
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws GrantsDomainException dossier_not_found
     */
    public function find(string $id): Transition50Dossier
    {
        return Transition50Dossier::query()->with('project')->find($id) ?? throw GrantsDomainException::because('dossier_not_found', [], 404);
    }

    /**
     * Calculator without saving: the class, the PV bonus, the credit by bracket and the F24 quotas the credit would be split in.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    public function simulate(array $data): array
    {
        $tier = $this->calculator->classify($this->float($data, 'energy_reduction_facility_pct'), $this->float($data, 'energy_reduction_process_pct'));
        $result = $this->calculator->calculate(
            (float) ($data['investment_amount'] ?? 0),
            (float) ($data['pv_investment_amount'] ?? 0),
            PvTier::tryFrom((string) ($data['pv_module_enea_registry_tier'] ?? 'none')) ?? PvTier::None,
            $tier,
        );

        return array_merge($result, [
            'tier' => $tier->value,
            'quotas' => $this->ceilings->preview($result['credit_amount'], ProjectType::Transition50It->defaultInstallments(), (int) date('Y') + 1),
        ]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(string $projectId, array $data, ?string $userId): Transition50Dossier
    {
        $project = $this->projects->find($projectId);

        if ($project->project_type !== ProjectType::Transition50It) {
            throw GrantsDomainException::because('dossier_project_type', ['type' => $project->project_type->value]);
        }

        $dossier = new Transition50Dossier(Arr::only($data, self::FIELDS) + ['project_id' => $project->id, 'created_by' => $userId, 'status' => DossierStatus::Draft->value]);
        $this->recalculate($dossier);
        $dossier->save();

        return $this->find((string) $dossier->id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): Transition50Dossier
    {
        $dossier = $this->find($id);
        $this->assertOpen($dossier);

        $dossier->fill(Arr::only($data, self::FIELDS));
        $this->recalculate($dossier);
        $dossier->save();

        return $this->afterChange($dossier);
    }

    /**
     * GSE ex-ante communication (before the investment): protocol, date and outcome.
     *
     * @param  array<string, mixed>  $data
     */
    public function exAnte(string $id, array $data): Transition50Dossier
    {
        $dossier = $this->find($id);
        $this->assertOpen($dossier);

        if ($dossier->energy_reduction_tier === EnergyTier::None) {
            throw GrantsDomainException::because('energy_threshold_not_met');
        }

        $status = GseStatus::from((string) $data['status']);
        $dossier->forceFill([
            'gse_ex_ante_protocol' => $data['protocol'], 'gse_ex_ante_date' => $data['date'], 'gse_ex_ante_status' => $status->value,
            'status' => $status === GseStatus::Accepted ? DossierStatus::ExAnte->value : $dossier->status->value,
        ])->save();

        return $this->afterChange($dossier);
    }

    /**
     * Delivery and interconnection of the asset to the factory network (verified against the asset and, when linked, the IoT device).
     *
     * @param  array<string, mixed>  $data
     */
    public function interconnection(string $id, array $data): Transition50Dossier
    {
        $dossier = $this->find($id);
        $this->assertOpen($dossier);

        if ($dossier->fixed_asset_id === null) {
            throw GrantsDomainException::because('asset_required');
        }

        if ($dossier->gse_ex_ante_status !== GseStatus::Accepted) {
            throw GrantsDomainException::because('ex_ante_required');
        }

        $verified = (bool) $data['verified'];
        $dossier->forceFill([
            'interconnection_date' => $data['date'], 'interconnection_verified' => $verified, 'iot_device_id' => $data['iot_device_id'] ?? $dossier->iot_device_id,
            'status' => $verified ? DossierStatus::Active->value : $dossier->status->value,
        ])->save();

        return $this->afterChange($dossier);
    }

    /**
     * GSE ex-post communication (after the interconnection, with the certification of the savings).
     *
     * @param  array<string, mixed>  $data
     */
    public function exPost(string $id, array $data): Transition50Dossier
    {
        $dossier = $this->find($id);
        $this->assertOpen($dossier);

        if (! $dossier->interconnection_verified) {
            throw GrantsDomainException::because('ex_post_requires_interconnection');
        }

        $dossier->forceFill([
            'gse_ex_post_protocol' => $data['protocol'], 'gse_ex_post_date' => $data['date'], 'gse_ex_post_status' => GseStatus::from((string) $data['status'])->value,
        ])->save();

        return $this->afterChange($dossier);
    }

    /**
     * Certification of the investment by the legal auditor / certifier.
     *
     * @param  array<string, mixed>  $data
     */
    public function auditorCertification(string $id, array $data): Transition50Dossier
    {
        $dossier = $this->find($id);
        $this->assertOpen($dossier);

        if (! $dossier->interconnection_verified) {
            throw GrantsDomainException::because('ex_post_requires_interconnection');
        }

        $dossier->forceFill([
            'auditor_certification_ref' => $data['reference'], 'auditor_certification_date' => $data['date'], 'auditor_certified' => (bool) $data['certified'],
        ])->save();

        return $this->afterChange($dossier);
    }

    /**
     * Closes the dossier. Refused while an invoice of the project still misses the CUP or the statutory clause.
     */
    public function close(string $id): Transition50Dossier
    {
        $dossier = $this->find($id);
        $this->assertOpen($dossier);

        $open = $this->openAnomalies($dossier);

        if ($open > 0) {
            throw GrantsDomainException::because('close_blocked_invoice_anomalies', ['count' => $open]);
        }

        $dossier->forceFill(['status' => DossierStatus::Closed->value, 'closed_at' => now()])->save();

        return $this->afterChange($dossier);
    }

    public function openAnomalies(Transition50Dossier $dossier): int
    {
        return $this->invoiceChecks($dossier)->get()->filter(static fn (InvoiceComplianceCheck $check): bool => $check->compliance_status->isOpen())->count();
    }

    /**
     * Evaluates the five pillars from the data of the project and stores the state on the dossier.
     *
     * @return array<string, mixed>
     */
    public function pillars(Transition50Dossier $dossier): array
    {
        $orders = PurchaseOrderLink::query()->where('project_id', $dossier->project_id)->get();
        $checks = $this->invoiceChecks($dossier)->get();
        $quotas = F24CreditCeiling::query()->where('dossier_id', $dossier->id)->get();

        $pillars = $this->pillars->evaluate([
            'orders_total' => $orders->count(),
            'orders_annotated' => $orders->whereNotNull('annotated_at')->count(),
            'invoices_total' => $checks->count(),
            'invoices_open' => $checks->filter(static fn (InvoiceComplianceCheck $check): bool => $check->compliance_status->isOpen())->count(),
            'has_asset' => $dossier->fixed_asset_id !== null,
            'interconnection_verified' => $dossier->interconnection_verified,
            'iot_linked' => $dossier->iot_device_id !== null,
            'ex_post_submitted' => in_array($dossier->gse_ex_post_status, [GseStatus::Submitted, GseStatus::Accepted], true),
            'auditor_certified' => $dossier->auditor_certified,
            'quotas_total' => $quotas->count(),
            'quotas_unlocked' => $quotas->where('unlock_condition_met', true)->count(),
            'deferred_rows' => DeferredIncomeSchedule::query()->where('dossier_id', $dossier->id)->count(),
        ]);

        $state = ['pillars' => $pillars, 'overall' => $this->pillars->overall($pillars)->value, 'evaluated_at' => now()->toIso8601String()];
        $dossier->forceFill(['compliance_pillars_state' => $state])->save();

        return $state;
    }

    private function afterChange(Transition50Dossier $dossier): Transition50Dossier
    {
        $this->ceilings->refreshUnlock($dossier);
        $this->pillars($dossier);

        return $this->find((string) $dossier->id);
    }

    private function recalculate(Transition50Dossier $dossier): void
    {
        $tier = $this->calculator->classify($this->float($dossier->getAttributes(), 'energy_reduction_facility_pct'), $this->float($dossier->getAttributes(), 'energy_reduction_process_pct'));
        $pv = $dossier->pv_module_enea_registry_tier ?? PvTier::None;
        $result = $this->calculator->calculate((float) $dossier->investment_amount, (float) $dossier->pv_investment_amount, $pv, $tier);

        $dossier->forceFill([
            'energy_reduction_tier' => $tier->value, 'pv_bonus_amount' => $result['pv_bonus_amount'], 'calculated_tax_credit_rate' => $result['credit_rate_pct'],
            'calculated_tax_credit_amount' => $result['credit_amount'],
        ]);
    }

    private function assertOpen(Transition50Dossier $dossier): void
    {
        if ($dossier->status === DossierStatus::Closed) {
            throw GrantsDomainException::because('dossier_closed');
        }
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function float(array $data, string $key): ?float
    {
        return isset($data[$key]) && $data[$key] !== '' ? (float) $data[$key] : null;
    }

    /**
     * Checks of the dossier and the project level checks (no dossier) of the same project.
     *
     * @return Builder<InvoiceComplianceCheck>
     */
    private function invoiceChecks(Transition50Dossier $dossier): Builder
    {
        return InvoiceComplianceCheck::query()->where('project_id', $dossier->project_id)
            ->where(static fn ($query) => $query->where('dossier_id', $dossier->id)->orWhereNull('dossier_id'));
    }
}
