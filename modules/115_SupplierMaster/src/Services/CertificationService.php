<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Illuminate\Support\Carbon;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\Event;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Models\SupplierDocument;
use Modules\SupplierMaster\Domain\Enums\CertificationState;
use Modules\SupplierMaster\Events\SupplierCertificationChanged;
use Modules\SupplierMaster\Models\SupplierProfile;

/**
 * Document and certification vault: validity state of each certificate, the validity matrix per supplier against the
 * documents the country requires, and the issues that block purchase orders.
 */
final readonly class CertificationService
{
    public function __construct(private SupplierMasterAudit $audit) {}

    public function countryOf(Supplier $supplier): string
    {
        $country = SupplierProfile::query()->where('supplier_id', $supplier->id)->value('country_code');

        if (is_string($country) && $country !== '') {
            return $country;
        }

        $vat = strtoupper((string) $supplier->vat_number);

        return str_starts_with($vat, 'CHE') || str_starts_with($vat, 'CH') ? 'CH' : 'IT';
    }

    /**
     * @return list<string> document types the country requires
     */
    public function requiredTypes(string $country): array
    {
        $promoted = array_keys(array_filter((array) config('supplier_master.tenant_mandatory_types', [])));

        return array_values(array_unique([...(array) config("supplier_master.document_types.{$country}.required", []), ...$promoted]));
    }

    /**
     * Expiry date of a document of the type issued on the given day, when the type has a default validity.
     */
    public function defaultExpiry(string $documentType, ?string $issuedAt): ?string
    {
        $months = config("supplier_master.default_validity_months.{$documentType}");

        if (! is_numeric($months) || $issuedAt === null || $issuedAt === '') {
            return null;
        }

        return Carbon::parse($issuedAt)->addMonthsNoOverflow((int) $months)->toDateString();
    }

    public function state(SupplierDocument $document, ?string $onDate = null): CertificationState
    {
        $day = $onDate ?? now()->toDateString();

        if ($document->expires_at !== null && $document->expires_at->toDateString() < $day) {
            return CertificationState::Expired;
        }

        if ($document->verification_status === 'pending') {
            return CertificationState::PendingVerification;
        }

        if ($document->expires_at !== null) {
            $limit = Carbon::parse($day)->addDays((int) config('supplier_master.expiring_soon_days', 30))->toDateString();

            if ($document->expires_at->toDateString() <= $limit) {
                return CertificationState::ExpiringSoon;
            }
        }

        return CertificationState::Valid;
    }

    /**
     * The newest document of each type of the supplier.
     *
     * @return Collection<string, SupplierDocument>
     */
    public function latestByType(Supplier $supplier): Collection
    {
        return SupplierDocument::query()
            ->where('supplier_id', $supplier->id)
            ->orderByRaw('expires_at IS NULL DESC')
            ->orderByDesc('expires_at')
            ->orderByDesc('created_at')
            ->get()
            ->unique('document_type')
            ->keyBy('document_type');
    }

    /**
     * Validity matrix: one row per required type (even if missing) and per document type held.
     *
     * @return list<array{document_type: string, required: bool, document_id: ?string, state: string, certificate_number: ?string, expires_at: ?string, days_left: ?int, is_blocking: bool, verification_status: ?string}>
     */
    public function matrix(Supplier $supplier, ?string $onDate = null): array
    {
        $day = $onDate ?? now()->toDateString();
        $country = $this->countryOf($supplier);
        $required = $this->requiredTypes($country);
        $held = $this->latestByType($supplier);
        $rows = [];

        foreach ($required as $type) {
            if (! $held->has($type)) {
                $rows[] = ['document_type' => $type, 'required' => true, 'document_id' => null, 'state' => 'missing', 'certificate_number' => null, 'expires_at' => null, 'days_left' => null, 'is_blocking' => true, 'verification_status' => null];
            }
        }

        foreach ($held as $type => $document) {
            $rows[] = [
                'document_type' => (string) $type,
                'required' => in_array($type, $required, true),
                'document_id' => $document->id,
                'state' => $this->state($document, $day)->value,
                'certificate_number' => $document->certificate_number,
                'expires_at' => $document->expires_at?->toDateString(),
                'days_left' => $document->expires_at === null ? null : (int) Carbon::parse($day)->startOfDay()->diffInDays($document->expires_at->startOfDay(), false),
                'is_blocking' => (bool) $document->is_blocking || in_array($type, $required, true),
                'verification_status' => $document->verification_status,
            ];
        }

        return $rows;
    }

    /**
     * Issues that block purchase orders: a required or blocking certificate that is missing, rejected or expired.
     *
     * @return list<array{code: string, document_type: string}>
     */
    public function blockingIssues(Supplier $supplier, ?string $onDate = null): array
    {
        $exempt = in_array(SupplierProfile::query()->where('supplier_id', $supplier->id)->value('supplier_type'), (array) config('supplier_master.exempt_supplier_types', []), true);

        if ($exempt) {
            return [];
        }

        $issues = [];

        foreach ($this->matrix($supplier, $onDate) as $row) {
            if (! $row['is_blocking']) {
                continue;
            }

            if ($row['state'] === 'missing') {
                $issues[] = ['code' => 'certification_missing', 'document_type' => $row['document_type']];
            } elseif ($row['state'] === CertificationState::Expired->value) {
                $issues[] = ['code' => 'certification_expired', 'document_type' => $row['document_type']];
            } elseif ($row['verification_status'] === 'rejected') {
                $issues[] = ['code' => 'certification_rejected', 'document_type' => $row['document_type']];
            }
        }

        return $issues;
    }

    /**
     * Compliance share (0-100): blocking and required certificates that are currently valid; null with no requirement.
     */
    public function validityScore(Supplier $supplier, ?string $onDate = null): ?float
    {
        $rows = array_values(array_filter($this->matrix($supplier, $onDate), static fn (array $row): bool => $row['is_blocking'] || $row['required']));

        if ($rows === []) {
            return null;
        }

        $valid = count(array_filter($rows, static fn (array $row): bool => in_array($row['state'], ['valid', 'expiring_soon', 'pending_verification'], true) && $row['verification_status'] !== 'rejected'));

        return round($valid / count($rows) * 100, 2);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function add(Supplier $supplier, array $data, ?string $userId): SupplierDocument
    {
        if (empty($data['expires_at'])) {
            $data['expires_at'] = $this->defaultExpiry((string) ($data['document_type'] ?? ''), $data['issued_at'] ?? null);
        }

        $document = SupplierDocument::query()->create(array_merge($data, [
            'supplier_id' => $supplier->id,
            'country_code' => $data['country_code'] ?? $this->countryOf($supplier),
            'verification_status' => 'pending',
            'created_by' => $userId,
        ]));

        $this->audit->record('SUPPLIER_CERTIFICATION_ADDED', $document, null, $document->only(['document_type', 'certificate_number', 'expires_at']));
        $this->changed($supplier, 'certification_added');

        return $document;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(SupplierDocument $document, array $data): SupplierDocument
    {
        $before = $document->only(['document_type', 'certificate_number', 'expires_at', 'is_blocking']);
        $document->update($data);

        // A renewed certificate (new expiry) has to be verified again.
        if (isset($data['expires_at']) && $document->wasChanged('expires_at')) {
            $document->update(['verification_status' => 'pending', 'verified_by' => null, 'verified_at' => null]);
        }

        $this->audit->record('SUPPLIER_CERTIFICATION_UPDATED', $document, $before, $document->only(array_keys($before)));
        $this->changed($document->supplier, 'certification_renewed');

        return $document->refresh();
    }

    public function verify(SupplierDocument $document, string $status, ?string $userId): SupplierDocument
    {
        $document->update(['verification_status' => $status, 'verified_by' => $userId, 'verified_at' => now()]);
        $this->audit->record('SUPPLIER_CERTIFICATION_VERIFIED', $document, null, ['verification_status' => $status]);
        $this->changed($document->supplier, 'certification_verified');

        return $document->refresh();
    }

    public function remove(SupplierDocument $document): void
    {
        $supplier = $document->supplier;
        $this->audit->record('SUPPLIER_CERTIFICATION_REMOVED', $document, $document->only(['document_type', 'certificate_number']), null);
        $document->delete();
        $this->changed($supplier, 'certification_removed');
    }

    public function changed(Supplier $supplier, string $reason): void
    {
        Event::dispatch(new SupplierCertificationChanged((string) $supplier->id, (string) $supplier->tenant_id, $reason));
    }
}
