<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use App\Domain\Audit\Concerns\HasImmutableAuditTrail;
use App\Domain\Audit\Contracts\AuditableEntityInterface;
use App\Models\User;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Illuminate\Support\Carbon;
use Modules\Workflow\Contracts\LockableByWorkflowInterface;
use Modules\Workflow\Models\WorkflowInstance;

/**
 * An employee of the company. Personal identifiers are encrypted at rest and never reach the audit ledger in clear.
 *
 * @property Carbon|null $hire_date
 * @property Carbon|null $birth_date
 * @property Carbon|null $termination_date
 * @property bool|null $is_eu_eea_ch_citizen
 * @property Carbon|null $status_started_on
 * @property Carbon|null $status_ends_on
 * @property string|null $status_reason
 * @property string|null $status_previous
 * @property Carbon|null $probation_end_date
 * @property Carbon|null $confirmation_date
 * @property array<array-key, string|array<string, mixed>>|null $equipment_assigned
 * @property array<string, mixed>|null $metadata
 */
final class Employee extends BaseEnterpriseModel implements AuditableEntityInterface, LockableByWorkflowInterface
{
    use HasImmutableAuditTrail;

    /** @var list<string> */
    protected array $auditMask = ['tax_code', 'social_security_number', 'ahv_number', 'iban'];

    protected bool $auditTrackReads = true;

    protected $table = 'hr_employees';

    protected function casts(): array
    {
        return [
            'personal_email' => 'encrypted',
            'phone' => 'encrypted',
            'tax_code' => 'encrypted',
            'social_security_number' => 'encrypted',
            'birth_date' => 'date',
            'hire_date' => 'date',
            'probation_end_date' => 'date',
            'confirmation_date' => 'date',
            'termination_date' => 'date',
            'rehire_date' => 'date',
            'processing_restricted_at' => 'datetime',
            'anonymized_at' => 'datetime',
            'base_annual_salary' => 'decimal:2',
            'hourly_cost_rate' => 'decimal:2',
            'fte_ratio' => 'decimal:2',
            'is_locked' => 'boolean',
            'is_within_20km_border_zone' => 'boolean',
            'dependent_children_count' => 'integer',
            'swiss_ahv_number' => 'encrypted',
            'italian_codice_fiscale' => 'encrypted',
            'iban' => 'encrypted',
            'medical_fitness_notes' => 'encrypted',
            'disciplinary_notes' => 'encrypted',
            'emergency_contact_encrypted' => 'encrypted:array',
            'emergency_contact' => 'array',
            'is_eu_eea_ch_citizen' => 'boolean',
            'status_started_on' => 'date',
            'status_ends_on' => 'date',
            'equipment_assigned' => 'array',
            'metadata' => 'array',
        ];
    }

    public function lockByWorkflow(WorkflowInstance $instance): void
    {
        $this->update([
            'workflow_instance_id' => $instance->id,
            'approval_status' => 'pending_approval',
            'is_locked' => true,
        ]);
    }

    public function isLockedByWorkflow(): bool
    {
        return (bool) $this->is_locked;
    }

    /**
     * @return HasMany<EmployeeEmergencyContact, $this>
     */
    public function emergencyContacts(): HasMany
    {
        return $this->hasMany(EmployeeEmergencyContact::class, 'employee_id')->orderBy('priority');
    }

    /**
     * @return HasMany<EmployeeResidencePermit, $this>
     */
    public function residencePermits(): HasMany
    {
        return $this->hasMany(EmployeeResidencePermit::class, 'employee_id')->orderByDesc('expires_on');
    }

    public function user(): BelongsTo
    {
        return $this->belongsTo(User::class, 'user_id');
    }

    /**
     * @return BelongsTo<Department, $this>
     */
    public function department(): BelongsTo
    {
        return $this->belongsTo(Department::class, 'department_id');
    }

    public function team(): BelongsTo
    {
        return $this->belongsTo(Team::class, 'team_id');
    }

    public function businessUnit(): BelongsTo
    {
        return $this->belongsTo(BusinessUnit::class, 'business_unit_id');
    }

    public function costCenter(): BelongsTo
    {
        return $this->belongsTo(CostCenter::class, 'cost_center_id');
    }

    /**
     * @return BelongsTo<Position, $this>
     */
    public function position(): BelongsTo
    {
        return $this->belongsTo(Position::class, 'position_id');
    }

    public function jobGrade(): BelongsTo
    {
        return $this->belongsTo(JobGrade::class, 'job_grade_id');
    }

    public function manager(): BelongsTo
    {
        return $this->belongsTo(self::class, 'manager_id');
    }

    public function directReports(): HasMany
    {
        return $this->hasMany(self::class, 'manager_id');
    }

    /**
     * @return HasOne<EmploymentContract, $this>
     */
    public function activeContract(): HasOne
    {
        return $this->hasOne(EmploymentContract::class, 'employee_id')->where('is_active', true);
    }

    public function contracts(): HasMany
    {
        return $this->hasMany(EmploymentContract::class, 'employee_id');
    }

    /**
     * @return HasMany<EmploymentContract, $this>
     */
    public function employmentContracts(): HasMany
    {
        return $this->contracts();
    }

    public function lifecycleEvents(): HasMany
    {
        return $this->hasMany(EmployeeLifecycleEvent::class, 'employee_id');
    }

    public function documents(): HasMany
    {
        return $this->hasMany(EmployeeDocument::class, 'employee_id');
    }

    public function leaveBalances(): HasMany
    {
        return $this->hasMany(LeaveBalance::class, 'employee_id');
    }

    public function leaveRequests(): HasMany
    {
        return $this->hasMany(LeaveRequest::class, 'employee_id');
    }

    public function attendanceRecords(): HasMany
    {
        return $this->hasMany(AttendanceRecord::class, 'employee_id');
    }

    public function timesheets(): HasMany
    {
        return $this->hasMany(Timesheet::class, 'employee_id');
    }

    public function employeeSkills(): HasMany
    {
        return $this->hasMany(EmployeeSkill::class, 'employee_id');
    }

    public function trainingRecords(): HasMany
    {
        return $this->hasMany(TrainingRecord::class, 'employee_id');
    }

    public function certifications(): HasMany
    {
        return $this->hasMany(Certification::class, 'employee_id');
    }

    public function performanceReviews(): HasMany
    {
        return $this->hasMany(PerformanceReview::class, 'employee_id');
    }

    /**
     * @return HasOne<SwissWorkPermitProfile, $this>
     */
    public function permitProfile(): HasOne
    {
        return $this->hasOne(SwissWorkPermitProfile::class, 'employee_id');
    }

    /**
     * @return HasMany<EmployeeDossierHistory, $this>
     */
    public function dossierHistory(): HasMany
    {
        return $this->hasMany(EmployeeDossierHistory::class, 'employee_id')->orderByDesc('effective_date')->orderByDesc('recorded_at');
    }

    /**
     * @return HasMany<EmployeeRemoteWorkLog, $this>
     */
    public function remoteWorkLogs(): HasMany
    {
        return $this->hasMany(EmployeeRemoteWorkLog::class, 'employee_id')->orderByDesc('work_date');
    }

    /**
     * @return HasMany<EmployeeDocumentDelivery, $this>
     */
    public function documentDeliveries(): HasMany
    {
        return $this->hasMany(EmployeeDocumentDelivery::class, 'employee_id')->orderByDesc('published_at');
    }

    /**
     * @return HasMany<EmployeeProfileChangeRequest, $this>
     */
    public function profileChangeRequests(): HasMany
    {
        return $this->hasMany(EmployeeProfileChangeRequest::class, 'employee_id')->orderByDesc('created_at');
    }
}
