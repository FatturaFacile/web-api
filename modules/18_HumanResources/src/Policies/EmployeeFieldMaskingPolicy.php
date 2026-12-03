<?php

declare(strict_types=1);

namespace Modules\HumanResources\Policies;

use App\Models\User;
use Modules\HumanResources\Models\Employee;

/**
 * Field-level masking policy (Mod 004 & Mod 096) for Employee Master Data & Digital Dossier.
 */
final class EmployeeFieldMaskingPolicy
{
    public const MASK = '••••••••';

    public function resolveAccessLevel(?User $user, Employee $employee): string
    {
        if ($user === null) {
            return 'none';
        }
        if ($user->can('hcm.dossier.view_sensitive') || $user->can('hcm.dossier.manage')) {
            return 'hr_sensitive';
        }
        if ((string) $employee->user_id === (string) $user->id) {
            return 'ess_self';
        }
        if ($user->can('hcm.dossier.view_team')) {
            return 'manager_team';
        }

        return 'none';
    }

    /**
     * @return array<string, mixed>
     */
    public function serializeDossier(Employee $employee, ?User $user): array
    {
        $level = $this->resolveAccessLevel($user, $employee);
        $isHr = $level === 'hr_sensitive';
        $isEss = $level === 'ess_self';
        $activeContract = $employee->employmentContracts()->where('is_active', true)->first();
        $permit = $employee->permitProfile;

        return [
            'id' => $employee->id,
            'tenant_id' => $employee->tenant_id,
            'legal_entity_id' => $employee->legal_entity_id,
            'employee_code' => $employee->employee_number,
            'first_name' => $employee->first_name,
            'last_name' => $employee->last_name,
            'status' => $employee->employment_status,
            'department_id' => $employee->department_id,
            'tax_residency_country' => $employee->tax_residency_country,
            'domicile_city' => $employee->domicile_city,
            'domicile_municipality_code' => $employee->domicile_municipality_code,
            'is_within_20km_border_zone' => (bool) $employee->is_within_20km_border_zone,
            'swiss_ahv_number' => ($isHr || $isEss) ? $employee->swiss_ahv_number : self::MASK,
            'italian_codice_fiscale' => ($isHr || $isEss) ? $employee->italian_codice_fiscale : self::MASK,
            'iban' => ($isHr || $isEss) ? $employee->iban : self::MASK,
            'medical_fitness_notes' => $isHr ? $employee->medical_fitness_notes : null,
            'disciplinary_notes' => $isHr ? $employee->disciplinary_notes : null,
            'access_level' => $level,
            'active_contract' => $activeContract === null ? null : [
                'id' => $activeContract->id,
                'contract_number' => $activeContract->contract_number,
                'contract_type' => $activeContract->contract_type,
                'fte_percentage' => $activeContract->fte_percentage,
                'weekly_hours' => $activeContract->weekly_hours,
                'work_location' => $activeContract->work_location,
                'currency' => $activeContract->currency,
                'base_annual_salary' => ($isHr || $isEss) ? $activeContract->base_annual_salary : self::MASK,
                'monthly_gross_salary' => ($isHr || $isEss) ? $activeContract->monthly_gross_salary : self::MASK,
                'hourly_rate' => ($isHr || $isEss) ? $activeContract->hourly_rate : self::MASK,
                'ch_quellensteuer_tariff_code' => ($isHr || $isEss) ? $activeContract->ch_quellensteuer_tariff_code : self::MASK,
                'it_ccnl_name' => $activeContract->it_ccnl_name,
                'it_ccnl_level' => $activeContract->it_ccnl_level,
            ],
            'permit_profile' => $permit === null ? null : [
                'id' => $permit->id,
                'permit_type' => $permit->permit_type,
                'issuing_canton' => $permit->issuing_canton,
                'permit_expiry_date' => $permit->permit_expiry_date?->toDateString(),
                'cross_border_regime' => $permit->cross_border_regime,
                'weekly_return_confirmed' => (bool) $permit->weekly_return_confirmed,
                'telework_percentage_ytd' => $permit->teleworkPercentageYtd(),
                'telework_alert_level' => $permit->teleworkAlertLevel(),
            ],
        ];
    }
}
