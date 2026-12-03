<?php

declare(strict_types=1);

namespace Modules\HumanResources\Actions;

use App\Models\User;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use InvalidArgumentException;
use Modules\HumanResources\Models\BorderMunicipality;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\EmployeeDocumentAccessLog;
use Modules\HumanResources\Models\EmployeeDocumentDelivery;
use Modules\HumanResources\Models\EmployeeDossierHistory;
use Modules\HumanResources\Models\EmploymentContract;
use Modules\HumanResources\Services\FiscalIdentifierValidator;

/**
 * CQRS Command & Query Handler for Employee Master Data & Digital Dossier (Mod 068).
 */
final class HcmDossierService
{
    public function __construct(
        private readonly FiscalIdentifierValidator $validator,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function createOrUpdateDossier(array $data, ?Employee $existing = null, ?User $actor = null): Employee
    {
        if (! empty($data['swiss_ahv_number']) && ! $this->validator->isValidSwissAhv((string) $data['swiss_ahv_number'])) {
            throw new InvalidArgumentException('HCM.VALIDATION.INVALID_AHV');
        }
        if (! empty($data['italian_codice_fiscale']) && ! $this->validator->isValidItalianCodiceFiscale((string) $data['italian_codice_fiscale'])) {
            throw new InvalidArgumentException('HCM.VALIDATION.INVALID_CF');
        }
        if (! empty($data['iban']) && ! $this->validator->isValidIban((string) $data['iban'])) {
            throw new InvalidArgumentException('HCM.VALIDATION.INVALID_IBAN');
        }

        if (! empty($data['swiss_ahv_number'])) {
            $data['swiss_ahv_hash'] = $this->validator->blindIndex((string) $data['swiss_ahv_number']);
        }
        if (! empty($data['italian_codice_fiscale'])) {
            $data['italian_cf_hash'] = $this->validator->blindIndex((string) $data['italian_codice_fiscale']);
        }
        if (! empty($data['iban'])) {
            $data['iban_hash'] = $this->validator->blindIndex((string) $data['iban']);
        }

        if (! empty($data['domicile_municipality_code']) && ! array_key_exists('is_within_20km_border_zone', $data)) {
            $data['is_within_20km_border_zone'] = BorderMunicipality::query()
                ->where('istat_code', (string) $data['domicile_municipality_code'])
                ->where('is_within_20km', true)
                ->exists();
        }

        return DB::transaction(function () use ($data, $existing, $actor): Employee {
            $previous = $existing?->toArray();
            if ($existing !== null) {
                $existing->update($data);
                $employee = $existing->fresh() ?? $existing;
            } else {
                $employee = Employee::query()->create(array_merge(['id' => (string) Str::uuid()], $data));
            }

            EmployeeDossierHistory::query()->create([
                'id' => (string) Str::uuid(),
                'tenant_id' => $employee->tenant_id,
                'employee_id' => $employee->id,
                'change_type' => $existing === null ? 'hire' : 'regime_change',
                'effective_date' => now()->toDateString(),
                'recorded_at' => now(),
                'recorded_by_user_id' => $actor?->id,
                'previous_snapshot_encrypted' => $previous,
                'new_snapshot_encrypted' => $employee->toArray(),
                'reason' => (string) ($data['reason'] ?? 'Dossier update'),
            ]);

            return $employee;
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function recordSalaryOrContractAmendment(Employee $employee, array $data, ?User $actor = null): EmploymentContract
    {
        return DB::transaction(function () use ($employee, $data, $actor): EmploymentContract {
            $prior = $employee->employmentContracts()->where('is_active', true)->first();
            $effectiveDate = Carbon::parse((string) ($data['effective_date'] ?? now()->toDateString()));

            if ($prior !== null) {
                $prior->update([
                    'is_active' => false,
                    'end_date' => $effectiveDate->copy()->subDay()->toDateString(),
                ]);
            }

            $contract = EmploymentContract::query()->create(array_merge([
                'id' => (string) Str::uuid(),
                'tenant_id' => $employee->tenant_id,
                'employee_id' => $employee->id,
                'start_date' => $effectiveDate->toDateString(),
                'is_active' => true,
            ], $data));

            if ($prior !== null) {
                $prior->update(['superseded_by_contract_id' => $contract->id]);
            }

            EmployeeDossierHistory::query()->create([
                'id' => (string) Str::uuid(),
                'tenant_id' => $employee->tenant_id,
                'employee_id' => $employee->id,
                'contract_id' => $contract->id,
                'change_type' => (string) ($data['change_type'] ?? 'salary_amendment'),
                'effective_date' => $effectiveDate->toDateString(),
                'recorded_at' => now(),
                'recorded_by_user_id' => $actor?->id,
                'previous_snapshot_encrypted' => $prior?->toArray(),
                'new_snapshot_encrypted' => $contract->toArray(),
                'reason' => (string) ($data['reason'] ?? 'Contract amendment'),
            ]);

            return $contract;
        });
    }

    public function evaluateCrossBorderRegime(?Carbon $firstCrossBorderDate, bool $isWithin20km): string
    {
        if (! $isWithin20km || $firstCrossBorderDate === null) {
            return 'NotApplicable';
        }

        return $firstCrossBorderDate->lt(Carbon::parse('2023-07-17'))
            ? 'OldFrontaliere_Pre17July2023'
            : 'NewFrontaliere_Post17July2023';
    }

    public function recordDocumentReceiptProof(
        EmployeeDocumentDelivery $delivery,
        string $action,
        ?User $actor,
        ?string $ip,
        ?string $userAgent,
    ): void {
        if ($action === 'viewed' && $delivery->viewed_at === null) {
            $delivery->update([
                'viewed_at' => now(),
                'viewed_ip' => $ip,
                'viewed_user_agent' => $userAgent,
            ]);
        }

        if ($action === 'downloaded' && $delivery->downloaded_at === null) {
            $delivery->update([
                'downloaded_at' => now(),
                'downloaded_ip' => $ip,
                'downloaded_user_agent' => $userAgent,
            ]);
        }

        EmployeeDocumentAccessLog::query()->create([
            'id' => (string) Str::uuid(),
            'tenant_id' => $delivery->tenant_id,
            'delivery_id' => $delivery->id,
            'employee_id' => $delivery->employee_id,
            'actor_user_id' => $actor?->id,
            'action' => $action,
            'ip_address' => $ip,
            'user_agent' => $userAgent,
            'occurred_at' => now(),
        ]);
    }
}
