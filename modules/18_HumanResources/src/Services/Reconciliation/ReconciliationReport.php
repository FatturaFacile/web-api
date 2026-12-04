<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\Reconciliation;

/**
 * The result of the monthly payroll reconciliation: the payable hours per employee and in total, and the anomalies found.
 */
final readonly class ReconciliationReport
{
    /**
     * @param  'open'|'closed'|'reopened'  $closingStatus
     * @param  list<array<string, mixed>>  $employees  one row per employee, with the `breakdown` of PayableHours::toArray()
     * @param  array<string, mixed>  $totals  PayableHours::toArray() of the whole company
     * @param  list<ReconciliationAnomaly>  $anomalies
     */
    public function __construct(
        public int $year,
        public int $month,
        public string $from,
        public string $to,
        public string $closingStatus,
        public ?string $closingId,
        public array $employees,
        public array $totals,
        public array $anomalies,
    ) {}

    public function blockingCount(): int
    {
        return count(array_filter($this->anomalies, static fn (ReconciliationAnomaly $anomaly): bool => $anomaly->isBlocking()));
    }

    public function warningCount(): int
    {
        return count($this->anomalies) - $this->blockingCount();
    }

    public function isLocked(): bool
    {
        return $this->closingStatus === 'closed';
    }

    /**
     * A month can be locked without an override when no blocking anomaly remains and it is not locked yet.
     */
    public function canLock(): bool
    {
        return ! $this->isLocked() && $this->blockingCount() === 0;
    }

    /**
     * @return list<array<string, mixed>>
     */
    public function anomaliesAsArrays(): array
    {
        return array_map(static fn (ReconciliationAnomaly $anomaly): array => $anomaly->toArray(), $this->anomalies);
    }

    /**
     * One page of the anomalies, optionally filtered. The order is blocking first, then employee, day and code.
     *
     * @return array{items: list<array<string, mixed>>, total: int, page: int, per_page: int, last_page: int}
     */
    public function anomalyPage(?string $severity, ?string $code, ?string $employeeId, int $page, int $perPage): array
    {
        $matching = array_values(array_filter(
            $this->anomalies,
            static fn (ReconciliationAnomaly $anomaly): bool => ($severity === null || $anomaly->severity === $severity)
                && ($code === null || $anomaly->code === $code)
                && ($employeeId === null || $anomaly->employeeId === $employeeId),
        ));
        $perPage = max(1, $perPage);
        $page = max(1, $page);

        return [
            'items' => array_map(
                static fn (ReconciliationAnomaly $anomaly): array => $anomaly->toArray(),
                array_slice($matching, ($page - 1) * $perPage, $perPage),
            ),
            'total' => count($matching),
            'page' => $page,
            'per_page' => $perPage,
            'last_page' => max(1, (int) ceil(count($matching) / $perPage)),
        ];
    }

    /**
     * @return array{employees: int, blocking_anomalies: int, warning_anomalies: int, can_lock: bool, locked: bool}
     */
    public function summary(): array
    {
        return [
            'employees' => count($this->employees),
            'blocking_anomalies' => $this->blockingCount(),
            'warning_anomalies' => $this->warningCount(),
            'can_lock' => $this->canLock(),
            'locked' => $this->isLocked(),
        ];
    }
}
