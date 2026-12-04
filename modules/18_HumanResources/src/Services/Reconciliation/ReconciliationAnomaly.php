<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\Reconciliation;

/**
 * One anomaly of the reconciliation, bound to an employee (and a day when it has one).
 */
final readonly class ReconciliationAnomaly
{
    /**
     * @param  'blocking'|'warning'  $severity
     * @param  array<string, mixed>  $details
     */
    public function __construct(
        public string $code,
        public string $severity,
        public string $employeeId,
        public string $employeeName,
        public ?string $date,
        public array $details = [],
    ) {}

    /**
     * @param  array{code: string, severity: string, date: ?string, details: array<string, mixed>}  $found  a rule result
     */
    public static function fromRule(array $found, string $employeeId, string $employeeName): self
    {
        return new self($found['code'], $found['severity'], $employeeId, $employeeName, $found['date'], $found['details']);
    }

    public function isBlocking(): bool
    {
        return $this->severity === AnomalyCode::Blocking;
    }

    /**
     * @return array{code: string, severity: string, employee_id: string, employee_name: string, date: string|null, details: array<string, mixed>}
     */
    public function toArray(): array
    {
        return [
            'code' => $this->code,
            'severity' => $this->severity,
            'employee_id' => $this->employeeId,
            'employee_name' => $this->employeeName,
            'date' => $this->date,
            'details' => $this->details,
        ];
    }
}
