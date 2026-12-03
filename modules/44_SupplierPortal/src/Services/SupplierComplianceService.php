<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Models\Contact;
use Illuminate\Support\Collection;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Contracts\SupplierComplianceStatusInterface;
use Modules\SupplierPortal\Enums\ComplianceScope;
use Modules\SupplierPortal\Models\ComplianceOverride;
use Modules\SupplierPortal\Models\DocumentRequirement;
use Modules\SupplierPortal\Models\SupplierDocumentSubmission;
use Modules\SupplierPortal\Models\SupplierOnboarding;
use Modules\SupplierPortal\Support\InTenant;

/**
 * The compliance dossier of a supplier: for every requirement that applies to it (country and supplier category), the
 * document that counts today and its state. A requirement is satisfied only by an approved document that has not
 * expired; a pending renewal does not replace a valid document, but a pending first upload does not satisfy the
 * requirement either. Blocking issues are the unsatisfied requirements of criticality BLOCKING.
 *
 * @phpstan-type DossierRow array{requirement: DocumentRequirement, submission: ?SupplierDocumentSubmission, pending_renewal: ?SupplierDocumentSubmission, status: string, reason: ?string, days_to_expiry: ?int, is_blocking: bool}
 */
final readonly class SupplierComplianceService implements SupplierComplianceStatusInterface
{
    public const string Missing = 'MISSING';

    public function __construct(private SupplierDocumentService $documents, private ComplianceOverrideService $overrides) {}

    /**
     * The country the requirements of a supplier are chosen for: its onboarding, then its contact, then Italy.
     */
    public function countryOf(Supplier $supplier): string
    {
        $onboarding = SupplierOnboarding::query()->where('supplier_id', $supplier->id)->first();

        if ($onboarding !== null) {
            return strtoupper((string) $onboarding->country);
        }

        $country = Contact::query()->whereKey($supplier->contact_id ?? $supplier->id)->value('country');

        return strtoupper((string) ($country ?: 'IT'));
    }

    /**
     * The dossier rows of a supplier, in the order of the requirements. Runs inside the company of the supplier.
     *
     * @return list<DossierRow>
     */
    public function dossier(Supplier $supplier): array
    {
        return InTenant::run((string) $supplier->tenant_id, function () use ($supplier): array {
            $requirements = $this->documents->requirementsFor($this->countryOf($supplier), $supplier->supplier_category_id === null ? null : (string) $supplier->supplier_category_id);

            $bySubmission = SupplierDocumentSubmission::query()
                ->where('supplier_id', $supplier->id)
                ->where('status', '!=', SupplierDocumentSubmission::Superseded)
                ->get()
                ->sortByDesc(static fn (SupplierDocumentSubmission $submission): string => ($submission->created_at?->format('Y-m-d H:i:s.u') ?? '').$submission->id)
                ->groupBy('requirement_id');

            $rows = [];

            foreach ($requirements as $requirement) {
                $rows[] = $this->row($requirement, $bySubmission->get($requirement->id, collect()));
            }

            return $rows;
        });
    }

    /**
     * Summary of the dossier: blocking issues, completeness and the overrides that cover the supplier today.
     *
     * @return array{is_blocked: bool, blocking_issues: list<array{requirement_id: string, code: string, reason: string}>, completeness_percent: ?string, required_count: int, approved_count: int, warning_count: int, overrides: list<ComplianceOverride>}
     */
    public function summary(Supplier $supplier): array
    {
        return InTenant::run((string) $supplier->tenant_id, function () use ($supplier): array {
            $rows = $this->dossier($supplier);
            $issues = $this->issuesOf($rows);
            $required = $this->requiredRows($rows);

            return [
                'is_blocked' => $issues !== [],
                'blocking_issues' => $issues,
                'completeness_percent' => $this->completenessOf($rows),
                'required_count' => count($required),
                'approved_count' => count(array_filter($required, static fn (array $row): bool => $row['status'] === 'APPROVED')),
                'warning_count' => count(array_filter($rows, static fn (array $row): bool => $row['reason'] !== null && ! $row['requirement']->isBlocking())),
                'overrides' => ComplianceOverride::query()->where('supplier_id', $supplier->id)->active()->orderBy('expires_at')->get()->all(),
            ];
        });
    }

    public function blockingIssues(string $tenantId, string $supplierId): array
    {
        return InTenant::run($tenantId, function () use ($tenantId, $supplierId): array {
            $supplier = Supplier::query()->where('tenant_id', $tenantId)->find($supplierId);

            return $supplier === null ? [] : $this->issuesOf($this->dossier($supplier));
        });
    }

    public function completenessPercent(string $tenantId, string $supplierId): ?string
    {
        return InTenant::run($tenantId, function () use ($tenantId, $supplierId): ?string {
            $supplier = Supplier::query()->where('tenant_id', $tenantId)->find($supplierId);

            return $supplier === null ? null : $this->completenessOf($this->dossier($supplier));
        });
    }

    /**
     * The override of the supplier that covers the scope, as the dossier shows it for a row: only the active ones count.
     */
    public function activeOverride(Supplier $supplier, ComplianceScope $scope): ?ComplianceOverride
    {
        return $this->overrides->activeFor((string) $supplier->tenant_id, (string) $supplier->id, $scope);
    }

    /**
     * @param  list<DossierRow>  $rows
     * @return list<array{requirement_id: string, code: string, reason: 'missing'|'rejected'|'expired'}>
     */
    public function issuesOf(array $rows): array
    {
        $issues = [];

        foreach ($rows as $row) {
            if ($row['is_blocking']) {
                $issues[] = ['requirement_id' => (string) $row['requirement']->id, 'code' => (string) $row['requirement']->code, 'reason' => (string) $row['reason']];
            }
        }

        return $issues;
    }

    /**
     * @param  list<DossierRow>  $rows
     */
    public function completenessOf(array $rows): ?string
    {
        $required = $this->requiredRows($rows);

        if ($required === []) {
            return null;
        }

        $approved = count(array_filter($required, static fn (array $row): bool => $row['status'] === 'APPROVED'));

        return Decimal::percentOf((string) $approved, (string) count($required), 2);
    }

    /**
     * Required rows: the mandatory requirements and the blocking ones.
     *
     * @param  list<DossierRow>  $rows
     * @return list<DossierRow>
     */
    private function requiredRows(array $rows): array
    {
        return array_values(array_filter($rows, static fn (array $row): bool => $row['requirement']->is_mandatory || $row['requirement']->isBlocking()));
    }

    /**
     * @param  Collection<int, SupplierDocumentSubmission>  $submissions  newest first, superseded ones left out
     * @return DossierRow
     */
    private function row(DocumentRequirement $requirement, Collection $submissions): array
    {
        $valid = $submissions->first(static fn (SupplierDocumentSubmission $submission): bool => $submission->isValidApproved());
        $latest = $submissions->first();
        $pending = $valid !== null && $latest !== null && (string) $latest->status === SupplierDocumentSubmission::Submitted ? $latest : null;

        if ($valid !== null) {
            $status = 'APPROVED';
            $reason = null;
            $current = $valid;
        } elseif ($latest === null) {
            $status = self::Missing;
            $reason = 'missing';
            $current = null;
        } else {
            $current = $latest;
            $verification = $latest->verificationStatus();
            $status = $verification->value;
            $hadExpired = $submissions->contains(static fn (SupplierDocumentSubmission $submission): bool => $submission->verificationStatus()->value === 'EXPIRED');
            $reason = match ($verification->value) {
                'REJECTED' => 'rejected',
                'EXPIRED' => 'expired',
                default => $hadExpired ? 'expired' : 'missing',
            };
        }

        return [
            'requirement' => $requirement,
            'submission' => $current,
            'pending_renewal' => $pending,
            'status' => $status,
            'reason' => $reason,
            'days_to_expiry' => $current?->daysToExpiry(),
            'is_blocking' => $reason !== null && $requirement->isBlocking(),
        ];
    }
}
