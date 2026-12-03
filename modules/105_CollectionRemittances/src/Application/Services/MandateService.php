<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Services;

use App\Services\Tenancy\TenantContext;
use Barryvdh\DomPDF\Facade\Pdf;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Arr;
use Modules\CollectionRemittances\Domain\Enums\MandateSequenceType;
use Modules\CollectionRemittances\Domain\Enums\MandateStatus;
use Modules\CollectionRemittances\Domain\Enums\SchemeType;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Domain\Services\BankingIdentifiers;
use Modules\CollectionRemittances\Models\DirectDebitMandate;

/**
 * Direct debit mandates (SEPA SDD Core / B2B, LSV+, BDD): creation with an automatic UMR, validation of the IBAN, BIC and creditor identifier, the
 * signed document, and the lifecycle (activate, suspend, revoke). A mandate cannot be activated without its signed document; a B2B mandate also needs a
 * business debtor and the registration of the mandate at the debtor bank.
 */
final class MandateService
{
    private const array FIELDS = [
        'customer_id', 'company_bank_account_id', 'scheme_type', 'creditor_identifier', 'debtor_iban', 'debtor_bic', 'debtor_name', 'debtor_address',
        'sequence_type', 'signed_at', 'esr_qrr_reference_prefix', 'bank_mandate_registered', 'debtor_is_business', 'ebill_direct_debit_active',
        'ebill_transition_status',
    ];

    public function __construct(private readonly TenantContext $tenantContext, private readonly RemittanceFileStore $store) {}

    /**
     * @param  array<string, mixed>  $filters  q, scheme_type, status, customer_id, sequence_type
     * @return LengthAwarePaginator<int, DirectDebitMandate>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = DirectDebitMandate::query()->with('customer')->orderByDesc('created_at');

        foreach (['scheme_type', 'status', 'customer_id', 'sequence_type'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static fn ($inner) => $inner
                ->whereRaw('LOWER(unique_mandate_reference) LIKE ?', [$term])
                ->orWhereRaw('LOWER(debtor_name) LIKE ?', [$term])
                ->orWhereRaw('LOWER(debtor_iban) LIKE ?', [$term]));
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws CollectionException mandate_not_found
     */
    public function find(string $id): DirectDebitMandate
    {
        return DirectDebitMandate::query()->with('customer')->find($id) ?? throw CollectionException::because('mandate_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): DirectDebitMandate
    {
        $payload = $this->normalize(Arr::only($data, self::FIELDS));
        $this->assertRules($payload);
        $tenantId = (string) $this->tenantContext->getTenantId();

        return DirectDebitMandate::query()->create($payload + [
            'tenant_id' => $tenantId,
            'company_id' => $tenantId,
            'unique_mandate_reference' => (string) ($data['unique_mandate_reference'] ?? $this->nextUmr()),
            'sequence_type' => $payload['sequence_type'] ?? MandateSequenceType::FRST->value,
            'status' => MandateStatus::DRAFT->value,
            'created_by' => $userId,
        ])->refresh()->load('customer');
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): DirectDebitMandate
    {
        $mandate = $this->find($id);

        if (! in_array($mandate->status, [MandateStatus::DRAFT, MandateStatus::PENDING_SIGNATURE, MandateStatus::SUSPENDED], true)) {
            throw CollectionException::because('mandate_not_editable', ['status' => $mandate->status->value]);
        }

        $payload = $this->normalize(Arr::only($data, self::FIELDS));
        $this->assertRules($payload + $mandate->only(self::FIELDS) + ['scheme_type' => $mandate->scheme_type->value]);
        $mandate->fill($payload + ['updated_by' => $userId])->save();

        return $mandate->refresh()->load('customer');
    }

    /**
     * Stores the signed mandate document; the mandate waits for its activation.
     */
    public function uploadSignedDocument(string $id, UploadedFile $file, ?string $signedAt, ?string $userId): DirectDebitMandate
    {
        $mandate = $this->find($id);

        if (in_array($mandate->status, [MandateStatus::REVOKED, MandateStatus::EXPIRED], true)) {
            throw CollectionException::because('mandate_not_editable', ['status' => $mandate->status->value]);
        }

        $content = (string) file_get_contents($file->getRealPath());
        $path = $this->store->storeMandateDocument((string) $mandate->tenant_id, (string) $mandate->id, $file->getClientOriginalName(), $content);

        $mandate->fill([
            'signed_mandate_document_path' => $path,
            'signed_mandate_document_sha256' => hash('sha256', $content),
            'signed_at' => $signedAt ?? $mandate->signed_at?->toDateString() ?? now()->toDateString(),
            'status' => $mandate->status === MandateStatus::DRAFT ? MandateStatus::PENDING_SIGNATURE : $mandate->status,
            'updated_by' => $userId,
        ])->save();

        return $mandate->refresh()->load('customer');
    }

    public function activate(string $id, ?string $userId): DirectDebitMandate
    {
        $mandate = $this->find($id);

        if (! in_array($mandate->status, [MandateStatus::DRAFT, MandateStatus::PENDING_SIGNATURE, MandateStatus::SUSPENDED], true)) {
            throw CollectionException::because('mandate_not_activatable', ['status' => $mandate->status->value]);
        }

        if ($mandate->signed_mandate_document_path === null || $mandate->signed_at === null) {
            throw CollectionException::because('mandate_document_required');
        }

        $this->assertRules($mandate->only(self::FIELDS) + ['scheme_type' => $mandate->scheme_type->value]);

        if ($mandate->scheme_type === SchemeType::SEPA_SDD_B2B && ! $mandate->bank_mandate_registered) {
            throw CollectionException::because('b2b_bank_mandate_not_registered');
        }

        $mandate->fill(['status' => MandateStatus::ACTIVE, 'revoked_at' => null, 'revocation_reason' => null, 'updated_by' => $userId])->save();

        return $mandate->refresh()->load('customer');
    }

    public function suspend(string $id, ?string $userId): DirectDebitMandate
    {
        $mandate = $this->find($id);

        if ($mandate->status !== MandateStatus::ACTIVE) {
            throw CollectionException::because('mandate_not_suspendable', ['status' => $mandate->status->value]);
        }

        $mandate->fill(['status' => MandateStatus::SUSPENDED, 'updated_by' => $userId])->save();

        return $mandate->refresh()->load('customer');
    }

    public function revoke(string $id, string $reason, ?string $userId): DirectDebitMandate
    {
        $mandate = $this->find($id);

        if (in_array($mandate->status, [MandateStatus::REVOKED, MandateStatus::EXPIRED], true)) {
            throw CollectionException::because('mandate_not_revocable', ['status' => $mandate->status->value]);
        }

        $mandate->fill(['status' => MandateStatus::REVOKED, 'revoked_at' => now(), 'revocation_reason' => $reason, 'updated_by' => $userId])->save();

        return $mandate->refresh()->load('customer');
    }

    /**
     * Printable mandate (A4): creditor, debtor, scheme, UMR and the signature box, in the language of the request.
     */
    public function pdf(string $id): string
    {
        $mandate = $this->find($id);
        $tenant = $this->tenantContext->getTenant();
        $e = static fn (?string $value): string => htmlspecialchars((string) $value, ENT_QUOTES, 'UTF-8');
        $scheme = $mandate->scheme_type;
        $text = static fn (string $key): string => __('collection_remittances.mandate_pdf.'.$key);

        $rows = [
            [$text('umr'), $mandate->unique_mandate_reference],
            [$text('scheme'), __('collection_remittances.schemes.'.$scheme->value)],
            [$text('creditor'), (string) ($tenant->legal_name ?? '')],
            [$text('creditor_id'), $mandate->creditor_identifier],
            [$text('debtor'), $mandate->debtor_name],
            [$text('debtor_address'), (string) $mandate->debtor_address],
            [$text('iban'), BankingIdentifiers::normalizeIban($mandate->debtor_iban)],
            [$text('bic'), (string) $mandate->debtor_bic],
            [$text('sequence'), $mandate->sequence_type->value],
        ];

        $html = '<html><head><meta charset="utf-8"><style>body{font-family:DejaVu Sans,sans-serif;font-size:12px}td{padding:5px 8px;border-bottom:1px solid #ccc}</style></head><body>'
            .'<h2>'.$e($text('title_'.($scheme->isSepa() ? 'sepa' : 'swiss'))).'</h2><table width="100%">';

        foreach ($rows as [$label, $value]) {
            $html .= '<tr><td width="35%"><b>'.$e($label).'</b></td><td>'.$e($value).'</td></tr>';
        }

        $html .= '</table><p>'.$e($text($scheme === SchemeType::SEPA_SDD_B2B ? 'authorization_b2b' : ($scheme->isSepa() ? 'authorization_core' : 'authorization_swiss'))).'</p>'
            .'<p style="margin-top:60px">'.$e($text('place_date')).': ____________________ &nbsp;&nbsp; '.$e($text('signature')).': ____________________</p></body></html>';

        return Pdf::loadHTML($html)->setPaper('a4')->output();
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return array<string, mixed>
     */
    private function normalize(array $payload): array
    {
        if (isset($payload['debtor_iban'])) {
            $payload['debtor_iban'] = BankingIdentifiers::normalizeIban((string) $payload['debtor_iban']);
        }

        if (isset($payload['debtor_bic'])) {
            $payload['debtor_bic'] = strtoupper(trim((string) $payload['debtor_bic'])) ?: null;
        }

        if (isset($payload['creditor_identifier'])) {
            $payload['creditor_identifier'] = strtoupper((string) preg_replace('/\s+/', '', (string) $payload['creditor_identifier']));
        }

        return $payload;
    }

    /**
     * Business rules of the data: IBAN checksum, BIC format, creditor identifier of the scheme, B2B business debtor, Swiss debtor account.
     *
     * @param  array<string, mixed>  $data
     */
    private function assertRules(array $data): void
    {
        $scheme = isset($data['scheme_type']) ? SchemeType::tryFrom((string) $data['scheme_type']) : null;

        if (isset($data['debtor_iban']) && ! BankingIdentifiers::isValidIban((string) $data['debtor_iban'])) {
            throw CollectionException::because('invalid_iban');
        }

        if (! empty($data['debtor_bic']) && ! BankingIdentifiers::isValidBic((string) $data['debtor_bic'])) {
            throw CollectionException::because('invalid_bic');
        }

        if ($scheme === null) {
            return;
        }

        if (isset($data['creditor_identifier'])) {
            $valid = $scheme->isSepa()
                ? BankingIdentifiers::isValidSepaCreditorId((string) $data['creditor_identifier'])
                : (bool) preg_match('/^[A-Z0-9]{3,10}$/', (string) $data['creditor_identifier']);

            if (! $valid) {
                throw CollectionException::because('invalid_creditor_identifier');
            }
        }

        if ($scheme === SchemeType::SEPA_SDD_B2B && array_key_exists('debtor_is_business', $data) && ! $data['debtor_is_business']) {
            throw CollectionException::because('b2b_requires_business_debtor');
        }

        if ($scheme->isSwiss() && isset($data['debtor_iban']) && BankingIdentifiers::swissClearingFromIban((string) $data['debtor_iban']) === null) {
            throw CollectionException::because('swiss_debtor_iban_required');
        }
    }

    private function nextUmr(): string
    {
        $year = now()->format('Y');
        $count = DirectDebitMandate::query()->withTrashed()->where('unique_mandate_reference', 'like', "UMR-{$year}-%")->count();

        do {
            $count++;
            $umr = sprintf('UMR-%s-%06d', $year, $count);
        } while (DirectDebitMandate::query()->withTrashed()->where('unique_mandate_reference', $umr)->exists());

        return $umr;
    }
}
