<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Exceptions\BusinessRuleException;
use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Models\SupplierDocument;
use Modules\Procurement\Services\SupplierQualificationService;
use Modules\SupplierPortal\Events\SupplierComplianceChanged;
use Modules\SupplierPortal\Models\DocumentRequirement;
use Modules\SupplierPortal\Models\SupplierDocumentSubmission;
use Modules\SupplierPortal\Support\SupplierDocumentCatalogue;

/**
 * Required documents of the suppliers: the catalogue of requirements per country and supplier category, the documents
 * sent for them and their review. An accepted document is mirrored in the qualification documents of the procurement
 * module, so the qualification expiry rules of that module keep working; a renewal supersedes the previous document of
 * the same type. Every change that can alter the compliance picture of a supplier dispatches SupplierComplianceChanged.
 */
final readonly class SupplierDocumentService
{
    public function __construct(
        private SupplierQualificationService $qualification,
        private SupplierRiskService $risk,
        private SupplierPortalLedger $ledger,
    ) {}

    /**
     * Creates the standard compliance templates (see SupplierDocumentCatalogue) the company does not have yet and fills
     * the metadata (translation keys, legal reference, authority, alert steps) of the ones created before those existed.
     * With $applyCriticality the criticality, mandatory flag and alert steps of the existing templates are aligned with
     * the catalogue as well; otherwise the choices of the company are left alone.
     *
     * @return array{created: int, updated: int}
     */
    public function seedDefaultsDetailed(string $tenantId, bool $applyCriticality = false): array
    {
        $created = 0;
        $updated = 0;

        foreach (SupplierDocumentCatalogue::all() as $index => $definition) {
            $existing = DocumentRequirement::query()->where('tenant_id', $tenantId)->where('code', $definition['code'])->first();

            if ($existing === null) {
                DocumentRequirement::create([...$definition, 'tenant_id' => $tenantId, 'is_active' => true, 'sort_order' => ($index + 1) * 10]);
                $created++;

                continue;
            }

            $changes = [];

            foreach (['name_key', 'description_key', 'legal_reference', 'issuing_authority'] as $column) {
                if ($existing->{$column} === null && $definition[$column] !== null) {
                    $changes[$column] = $definition[$column];
                }
            }

            if ($existing->alert_thresholds === null) {
                $changes['alert_thresholds'] = $definition['alert_thresholds'];
            }

            if ($applyCriticality) {
                $changes['criticality'] = $definition['criticality'];
                $changes['is_mandatory'] = $definition['is_mandatory'];
                $changes['alert_thresholds'] = $definition['alert_thresholds'];
                $changes['alert_days'] = $definition['alert_days'];
            }

            $changes = array_filter($changes, static fn (mixed $value, string $column): bool => $existing->getAttribute($column) !== $value, ARRAY_FILTER_USE_BOTH);

            if ($changes !== []) {
                $existing->update($changes);
                $updated++;
            }
        }

        if ($created > 0 || $updated > 0) {
            $this->announceRequirementChange($tenantId);
        }

        return ['created' => $created, 'updated' => $updated];
    }

    /**
     * Creates the default requirements the company does not have yet; returns how many were created.
     */
    public function seedDefaults(string $tenantId): int
    {
        return $this->seedDefaultsDetailed($tenantId)['created'];
    }

    /**
     * Active requirements that apply to the suppliers of a country, and of a supplier category when given (a requirement
     * without a category applies to every category).
     *
     * @return Collection<int, DocumentRequirement>
     */
    public function requirementsFor(string $country, ?string $categoryId = null): Collection
    {
        return DocumentRequirement::query()
            ->where('is_active', true)
            ->where(static fn (Builder $query) => $query->whereNull('country')->orWhere('country', strtoupper($country)))
            ->where(static fn (Builder $query) => $query->whereNull('supplier_category_id')->when($categoryId !== null, static fn (Builder $inner) => $inner->orWhere('supplier_category_id', $categoryId)))
            ->orderBy('sort_order')
            ->orderBy('code')
            ->get();
    }

    /**
     * Active requirements that apply to a supplier: its country and its supplier category.
     *
     * @return Collection<int, DocumentRequirement>
     */
    public function requirementsForSupplier(string $supplierId, string $country): Collection
    {
        $categoryId = Supplier::query()->whereKey($supplierId)->value('supplier_category_id');

        return $this->requirementsFor($country, $categoryId === null ? null : (string) $categoryId);
    }

    /**
     * Sends a document for a requirement: the file (when given) is stored, an earlier document of the same type that is
     * still waiting for review is superseded.
     *
     * @param  array{reference?: ?string, issued_at?: ?string, expires_at?: ?string, notes?: ?string}  $data
     */
    public function submit(Supplier $supplier, DocumentRequirement $requirement, array $data, ?UploadedFile $file, string $via, ?string $userId, ?string $onboardingId, string $country): SupplierDocumentSubmission
    {
        $categoryMismatch = $requirement->supplier_category_id !== null && (string) $requirement->supplier_category_id !== (string) $supplier->supplier_category_id;

        if (! $requirement->is_active || $categoryMismatch || ($requirement->country !== null && strtoupper((string) $requirement->country) !== strtoupper($country))) {
            throw new BusinessRuleException('This document type is not required from this supplier.');
        }

        $path = $file?->store("supplier-portal/{$supplier->tenant_id}/{$supplier->id}", (string) config('supplier_portal.documents_disk'));
        $hash = $file !== null && $file->getRealPath() !== false ? hash_file('sha256', $file->getRealPath()) : null;

        $submission = DB::transaction(function () use ($supplier, $requirement, $data, $file, $path, $hash, $via, $userId, $onboardingId): SupplierDocumentSubmission {
            $previous = SupplierDocumentSubmission::query()
                ->where('supplier_id', $supplier->id)
                ->where('requirement_id', $requirement->id)
                ->where('status', SupplierDocumentSubmission::Submitted)
                ->pluck('id')
                ->all();

            $submission = SupplierDocumentSubmission::create([
                'tenant_id' => $supplier->tenant_id,
                'supplier_id' => $supplier->id,
                'onboarding_id' => $onboardingId,
                'requirement_id' => $requirement->id,
                'status' => SupplierDocumentSubmission::Submitted,
                'reference' => $data['reference'] ?? null,
                'issued_at' => $data['issued_at'] ?? null,
                'expires_at' => $data['expires_at'] ?? null,
                'file_path' => $path === false ? null : $path,
                'original_name' => $file?->getClientOriginalName(),
                'mime_type' => $file?->getClientMimeType(),
                'file_size' => $file?->getSize(),
                'file_sha256' => $hash === false ? null : $hash,
                'submitted_via' => $via,
                'submitted_by' => $userId,
                'notes' => $data['notes'] ?? null,
            ]);

            if ($previous !== []) {
                SupplierDocumentSubmission::query()->whereIn('id', $previous)->update(['status' => SupplierDocumentSubmission::Superseded, 'superseded_by_id' => $submission->id]);
            }

            $this->ledger->record('SUPPLIER_DOCUMENT_SUBMITTED', $submission, ['supplier_id' => $supplier->id, 'requirement' => $requirement->code, 'via' => $via]);

            return $submission;
        });

        $this->announce($submission);

        return $submission;
    }

    /**
     * Accepts a document: it must be valid today, and carry an expiry date when the requirement asks for one (given, or
     * issue date plus the validity of the requirement).
     *
     * @param  array{reference?: ?string, issued_at?: ?string, expires_at?: ?string, reviewer_notes?: ?string}  $data
     *
     * @throws BusinessRuleException
     */
    public function accept(SupplierDocumentSubmission $submission, array $data, ?string $userId): SupplierDocumentSubmission
    {
        $accepted = DB::transaction(function () use ($submission, $data, $userId): SupplierDocumentSubmission {
            $locked = SupplierDocumentSubmission::query()->whereKey($submission->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== SupplierDocumentSubmission::Submitted) {
                throw new BusinessRuleException("A document in status {$locked->status} cannot be accepted.");
            }

            $requirement = DocumentRequirement::query()->findOrFail($locked->requirement_id);
            $issuedAt = $data['issued_at'] ?? $locked->issued_at?->toDateString();
            $expiresAt = $data['expires_at'] ?? $locked->expires_at?->toDateString();

            if ($expiresAt === null && $issuedAt !== null && $requirement->validity_days !== null) {
                $expiresAt = CarbonImmutable::parse($issuedAt)->addDays($requirement->validity_days)->toDateString();
            }

            if ($requirement->requires_expiry && $expiresAt === null) {
                throw new BusinessRuleException('This document type needs an expiry date.');
            }

            if ($expiresAt !== null && $expiresAt < now()->toDateString()) {
                throw new BusinessRuleException('An expired document cannot be accepted.');
            }

            $supplier = Supplier::query()->findOrFail($locked->supplier_id);
            $reference = $data['reference'] ?? $locked->reference;

            $this->supersedeAccepted($locked, $requirement);

            $mirror = $this->qualification->addDocument($supplier, [
                'document_type' => $requirement->code,
                'reference' => $reference,
                'issued_at' => $issuedAt,
                'expires_at' => $expiresAt,
                'is_mandatory' => $requirement->is_mandatory,
                'notes' => 'Supplier portal submission '.$locked->id,
            ], $userId);

            $locked->update([
                'status' => SupplierDocumentSubmission::Accepted,
                'reference' => $reference,
                'issued_at' => $issuedAt,
                'expires_at' => $expiresAt,
                'supplier_document_id' => $mirror->id,
                'reviewed_by' => $userId,
                'reviewed_at' => now(),
                'reviewer_notes' => $data['reviewer_notes'] ?? null,
                'rejection_reason' => null,
            ]);

            $this->ledger->record('SUPPLIER_DOCUMENT_ACCEPTED', $locked, ['supplier_id' => $supplier->id, 'requirement' => $requirement->code, 'expires_at' => $expiresAt]);
            $this->risk->evaluate($supplier);

            return $locked;
        });

        $this->announce($accepted);

        return $accepted;
    }

    /**
     * @throws BusinessRuleException
     */
    public function reject(SupplierDocumentSubmission $submission, string $reason, ?string $userId, ?string $reviewerNotes = null): SupplierDocumentSubmission
    {
        $rejected = DB::transaction(function () use ($submission, $reason, $userId, $reviewerNotes): SupplierDocumentSubmission {
            $locked = SupplierDocumentSubmission::query()->whereKey($submission->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== SupplierDocumentSubmission::Submitted) {
                throw new BusinessRuleException("A document in status {$locked->status} cannot be rejected.");
            }

            $locked->update(['status' => SupplierDocumentSubmission::Rejected, 'rejection_reason' => $reason, 'reviewer_notes' => $reviewerNotes, 'reviewed_by' => $userId, 'reviewed_at' => now()]);
            $this->ledger->record('SUPPLIER_DOCUMENT_REJECTED', $locked, ['supplier_id' => $locked->supplier_id]);

            return $locked;
        });

        $this->announce($rejected);

        return $rejected;
    }

    /**
     * Stores the EXPIRED transition of the accepted documents whose expiry date has passed (the history stays: the row
     * keeps its dates, file and reviewer) and announces the change for each supplier concerned. Runs inside the active
     * company; returns the documents moved.
     *
     * @return Collection<int, SupplierDocumentSubmission>
     */
    public function expireOverdue(): Collection
    {
        $expired = collect();

        SupplierDocumentSubmission::query()
            ->with('requirement')
            ->where('status', SupplierDocumentSubmission::Accepted)
            ->whereNotNull('expires_at')
            ->whereDate('expires_at', '<', now()->toDateString())
            ->each(function (SupplierDocumentSubmission $submission) use ($expired): void {
                $submission->update(['status' => SupplierDocumentSubmission::Expired, 'expired_at' => now()]);
                $this->ledger->record('SUPPLIER_DOCUMENT_EXPIRED', $submission, ['supplier_id' => $submission->supplier_id, 'requirement' => $submission->requirement?->code]);
                $expired->push($submission);
            });

        foreach ($expired->unique('supplier_id') as $submission) {
            $this->announce($submission);
        }

        return $expired;
    }

    /**
     * Every document of a supplier for a requirement, newest first: the history of reviews, replacements and expiries.
     *
     * @return Collection<int, SupplierDocumentSubmission>
     */
    public function history(string $supplierId, string $requirementId): Collection
    {
        return SupplierDocumentSubmission::query()
            ->with(['requirement', 'supplier'])
            ->where('supplier_id', $supplierId)
            ->where('requirement_id', $requirementId)
            ->orderByDesc('created_at')
            ->get();
    }

    /**
     * Mandatory requirements of the country with no accepted, unexpired document of the supplier.
     *
     * @return Collection<int, DocumentRequirement>
     */
    public function missingMandatory(string $supplierId, string $country): Collection
    {
        $valid = SupplierDocumentSubmission::query()
            ->where('supplier_id', $supplierId)
            ->where('status', SupplierDocumentSubmission::Accepted)
            ->where(static fn (Builder $query) => $query->whereNull('expires_at')->orWhere('expires_at', '>=', now()->toDateString()))
            ->pluck('requirement_id')
            ->all();

        return $this->requirementsForSupplier($supplierId, $country)->filter(static fn (DocumentRequirement $requirement): bool => $requirement->is_mandatory && ! in_array($requirement->id, $valid, true))->values();
    }

    /**
     * Mandatory requirements of the country the supplier has not sent anything for yet (or only got rejected).
     *
     * @return Collection<int, DocumentRequirement>
     */
    public function notYetSent(string $supplierId, string $country): Collection
    {
        $sent = SupplierDocumentSubmission::query()
            ->where('supplier_id', $supplierId)
            ->whereIn('status', [SupplierDocumentSubmission::Submitted, SupplierDocumentSubmission::Accepted])
            ->pluck('requirement_id')
            ->all();

        return $this->requirementsForSupplier($supplierId, $country)->filter(static fn (DocumentRequirement $requirement): bool => $requirement->is_mandatory && ! in_array($requirement->id, $sent, true))->values();
    }

    /**
     * Accepted documents expiring within the given days, already expired ones included, soonest first.
     *
     * @return Collection<int, SupplierDocumentSubmission>
     */
    public function expiring(int $withinDays): Collection
    {
        return SupplierDocumentSubmission::query()
            ->with(['requirement', 'supplier'])
            ->where('status', SupplierDocumentSubmission::Accepted)
            ->whereNotNull('expires_at')
            ->whereDate('expires_at', '<=', now()->addDays($withinDays)->toDateString())
            ->orderBy('expires_at')
            ->get();
    }

    /**
     * Tells the listeners (vendor rating, dossier caches) that the compliance picture of every supplier of the company
     * may have changed, after the requirements were created or edited.
     */
    public function announceRequirementChange(string $tenantId): void
    {
        $supplierIds = SupplierDocumentSubmission::query()->where('tenant_id', $tenantId)->distinct()->pluck('supplier_id')
            ->merge(DB::table('sp_onboardings')->where('tenant_id', $tenantId)->whereNull('deleted_at')->pluck('supplier_id'))
            ->unique();

        foreach ($supplierIds as $supplierId) {
            event(new SupplierComplianceChanged($tenantId, (string) $supplierId));
        }
    }

    /**
     * The document accepted before is replaced by the renewal: it stays as history and no longer counts as a mandatory
     * qualification document of the procurement module. An expired document is replaced too.
     */
    private function supersedeAccepted(SupplierDocumentSubmission $renewal, DocumentRequirement $requirement): void
    {
        $previous = SupplierDocumentSubmission::query()
            ->where('supplier_id', $renewal->supplier_id)
            ->where('requirement_id', $requirement->id)
            ->whereIn('status', [SupplierDocumentSubmission::Accepted, SupplierDocumentSubmission::Expired])
            ->whereKeyNot($renewal->id)
            ->get();

        foreach ($previous as $old) {
            $old->update(['status' => SupplierDocumentSubmission::Superseded, 'superseded_by_id' => $renewal->id]);

            if ($old->supplier_document_id !== null) {
                SupplierDocument::query()->whereKey($old->supplier_document_id)->update(['is_mandatory' => false]);
            }
        }
    }

    private function announce(SupplierDocumentSubmission $submission): void
    {
        event(new SupplierComplianceChanged((string) $submission->tenant_id, (string) $submission->supplier_id));
    }
}
