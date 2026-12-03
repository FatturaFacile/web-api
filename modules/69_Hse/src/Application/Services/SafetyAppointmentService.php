<?php

declare(strict_types=1);

namespace Modules\Hse\Application\Services;

use App\Models\Tenant;
use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Modules\Hse\Domain\Enums\CertificateStatus;
use Modules\Hse\Domain\Enums\Jurisdiction;
use Modules\Hse\Domain\Enums\SafetyAppointmentRole;
use Modules\Hse\Domain\Exceptions\HseException;
use Modules\Hse\Domain\Exceptions\HseNotFoundException;
use Modules\Hse\Infrastructure\Models\EmployeeSafetyCertificate;
use Modules\Hse\Infrastructure\Models\SafetyAppointment;
use Modules\HumanResources\Models\Employee;

/**
 * Registers and ends the safety appointments of the employees and tells whether an appointee lacks a valid certificate
 * that the role requires (for instance a first aid officer whose first aid course has expired).
 */
final class SafetyAppointmentService
{
    /**
     * @param  array{employee_id: string, role: string, valid_from: string, valid_to?: string|null, appointing_document_reference?: string|null, document_id?: string|null, notes?: string|null}  $data
     */
    public function create(string $tenantId, array $data, ?string $userId): SafetyAppointment
    {
        Employee::query()->where('tenant_id', $tenantId)->whereKey($data['employee_id'])->exists() || throw new HseNotFoundException('Unknown employee.');
        $role = SafetyAppointmentRole::from($data['role']);
        $this->assertRoleAllowed($tenantId, $role);
        $this->assertWindow($data['valid_from'], $data['valid_to'] ?? null);
        $this->assertNoOverlap($tenantId, $data['employee_id'], $role, $data['valid_from'], $data['valid_to'] ?? null, null);

        return SafetyAppointment::create([
            'tenant_id' => $tenantId, 'employee_id' => $data['employee_id'], 'role' => $role,
            'valid_from' => $data['valid_from'], 'valid_to' => $data['valid_to'] ?? null,
            'appointing_document_reference' => $data['appointing_document_reference'] ?? null,
            'document_id' => $data['document_id'] ?? null, 'notes' => $data['notes'] ?? null, 'created_by' => $userId,
        ]);
    }

    /**
     * @param  array{valid_from?: string, valid_to?: string|null, appointing_document_reference?: string|null, document_id?: string|null, notes?: string|null}  $data
     */
    public function update(string $tenantId, string $id, array $data, ?string $userId): SafetyAppointment
    {
        $appointment = $this->find($tenantId, $id);
        $appointment->revoked_at === null || throw new HseException('A revoked appointment cannot be changed.');

        $from = $data['valid_from'] ?? $appointment->valid_from->toDateString();
        $to = array_key_exists('valid_to', $data) ? $data['valid_to'] : $appointment->valid_to?->toDateString();
        $this->assertWindow($from, $to);
        $this->assertNoOverlap($tenantId, $appointment->employee_id, $appointment->role, $from, $to, $appointment->id);

        $appointment->fill([...$data, 'updated_by' => $userId])->save();

        return $appointment->refresh();
    }

    public function revoke(string $tenantId, string $id, ?string $userId): SafetyAppointment
    {
        $appointment = $this->find($tenantId, $id);

        if ($appointment->revoked_at === null) {
            $appointment->forceFill(['revoked_at' => now(), 'updated_by' => $userId])->save();
        }

        return $appointment->refresh();
    }

    public function find(string $tenantId, string $id): SafetyAppointment
    {
        return SafetyAppointment::query()->where('tenant_id', $tenantId)->whereKey($id)->first() ?? throw new HseNotFoundException('Unknown appointment.');
    }

    /**
     * @return array{lacks_valid_certificate: bool, missing_certificate_types: list<string>}
     */
    public function compliance(SafetyAppointment $appointment, CarbonImmutable $day, ?Collection $certificates = null): array
    {
        $certificates ??= EmployeeSafetyCertificate::query()->where('tenant_id', $appointment->tenant_id)->where('employee_id', $appointment->employee_id)->get();
        $missing = [];

        foreach ($appointment->role->requiredCertificateTypes() as $type) {
            $valid = $certificates->contains(fn (EmployeeSafetyCertificate $c): bool => $c->certificate_type === $type
                && $c->employee_id === $appointment->employee_id
                && ! in_array($c->statusAt($day), [CertificateStatus::Expired, CertificateStatus::Revoked], true));

            if (! $valid) {
                $missing[] = $type->value;
            }
        }

        return ['lacks_valid_certificate' => $missing !== [], 'missing_certificate_types' => $missing];
    }

    private function assertRoleAllowed(string $tenantId, SafetyAppointmentRole $role): void
    {
        $jurisdiction = Jurisdiction::forCountry(Tenant::query()->findOrFail($tenantId)->country);

        in_array($jurisdiction, $role->jurisdictions(), true) || throw new HseException('The role '.$role->value.' does not exist in the jurisdiction of this tenant.');
    }

    private function assertWindow(string $from, ?string $to): void
    {
        $to === null || $to >= $from || throw new HseException('An appointment cannot end before it starts.');
    }

    private function assertNoOverlap(string $tenantId, string $employeeId, SafetyAppointmentRole $role, string $from, ?string $to, ?string $ignoreId): void
    {
        $overlap = SafetyAppointment::query()->where('tenant_id', $tenantId)->where('employee_id', $employeeId)->where('role', $role->value)
            ->whereNull('revoked_at')
            ->when($ignoreId !== null, fn ($q) => $q->where('id', '!=', $ignoreId))
            ->where(fn ($q) => $q->whereNull('valid_to')->orWhere('valid_to', '>=', $from))
            ->when($to !== null, fn ($q) => $q->where('valid_from', '<=', $to))
            ->exists();

        ! $overlap || throw new HseException('The employee already holds this appointment in an overlapping period.');
    }
}
