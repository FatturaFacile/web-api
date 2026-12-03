<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\GrantsInnovation\Domain\Enums\ComplianceStatus;
use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;
use Modules\GrantsInnovation\Domain\Services\RegularizationPlanner;
use Modules\GrantsInnovation\Models\InvoiceComplianceCheck;
use Modules\GrantsInnovation\Models\PurchaseOrderLink;

/**
 * The checks of the supplier invoices (inspector table), the electronic regularisation workflow and the purchase order side of the subsidy: an order
 * linked to a project carries the CUP and the statutory clause of the project on its print-out.
 */
final class InvoiceComplianceService
{
    public function __construct(private readonly ProjectService $projects, private readonly RegularizationPlanner $planner) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, InvoiceComplianceCheck>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = InvoiceComplianceCheck::query()->orderByDesc('created_at');

        foreach (['project_id', 'dossier_id', 'compliance_status'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, (string) $filters[$column]);
            }
        }

        if (! empty($filters['open_only'])) {
            $query->whereIn('compliance_status', [ComplianceStatus::MissingCup->value, ComplianceStatus::MissingClause->value, ComplianceStatus::MissingBoth->value]);
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws GrantsDomainException check_not_found
     */
    public function find(string $id): InvoiceComplianceCheck
    {
        return InvoiceComplianceCheck::query()->find($id) ?? throw GrantsDomainException::because('check_not_found', [], 404);
    }

    /**
     * Generates the integration draft and the checklist of the regularisation (the check stays open until the regularisation is completed).
     */
    public function draftRegularization(string $id, string $documentType, ?string $notes): InvoiceComplianceCheck
    {
        $check = $this->find($id);
        $plan = $this->planner->plan($check->compliance_status, $documentType, $check->expected_cup_code, $check->expected_statutory_clause);

        $check->forceFill([
            'regularization_document_type' => $plan['document_type'],
            'regularization_notes' => $notes,
            'regularization_draft' => ['steps' => $plan['steps'], 'draft' => $plan['draft'], 'generated_at' => now()->toIso8601String()],
        ])->save();

        return $check->refresh();
    }

    /**
     * The regularisation document was issued and registered: the anomaly is resolved and the dossier can close.
     */
    public function completeRegularization(string $id, ?string $userId, ?string $notes): InvoiceComplianceCheck
    {
        $check = $this->find($id);

        if (! $check->compliance_status->isOpen()) {
            throw GrantsDomainException::because('regularization_not_needed');
        }

        if ($check->regularization_document_type === null) {
            throw GrantsDomainException::because('regularization_draft_required');
        }

        $check->forceFill([
            'compliance_status' => ComplianceStatus::Regularized->value, 'resolved_at' => now(), 'resolved_by' => $userId,
            'regularization_notes' => $notes ?? $check->regularization_notes,
        ])->save();

        return $check->refresh();
    }

    /**
     * Links a purchase order to a subsidised project.
     */
    public function linkPurchaseOrder(string $projectId, string $purchaseOrderId): PurchaseOrderLink
    {
        $project = $this->projects->find($projectId);
        $existing = PurchaseOrderLink::query()->where('purchase_order_id', $purchaseOrderId)->first();

        if ($existing !== null && (string) $existing->project_id !== (string) $project->id) {
            throw GrantsDomainException::because('order_linked_elsewhere');
        }

        return $existing ?? PurchaseOrderLink::query()->create(['project_id' => $project->id, 'purchase_order_id' => $purchaseOrderId]);
    }

    /**
     * CUP and statutory clause to print on the order; the first read marks the order as annotated (pillar 1).
     *
     * @return array{project_id: string, project_code: string, cup_code: ?string, statutory_clause: ?string, annotated_at: string}|null
     */
    public function annotation(string $purchaseOrderId): ?array
    {
        $link = PurchaseOrderLink::query()->where('purchase_order_id', $purchaseOrderId)->first();

        if ($link === null) {
            return null;
        }

        $project = $this->projects->find((string) $link->project_id);

        if ($link->annotated_at === null) {
            $link->forceFill(['annotated_at' => now()])->save();
        }

        return [
            'project_id' => (string) $project->id,
            'project_code' => $project->code,
            'cup_code' => $project->cup_code,
            'statutory_clause' => $project->statutory_clause_template,
            'annotated_at' => $link->annotated_at?->toIso8601String() ?? now()->toIso8601String(),
        ];
    }
}
