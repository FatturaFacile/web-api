<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\HealthExpenses\Models\HealthExpense;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\NutritionPractice\Domain\Enums\BillingDocumentKind;
use Modules\NutritionPractice\Domain\Enums\Jurisdiction;
use Modules\NutritionPractice\Domain\Enums\ServiceKind;
use Modules\NutritionPractice\Domain\Enums\TransmissionStatus;
use Modules\NutritionPractice\Domain\Exceptions\NutritionException;
use Modules\NutritionPractice\Domain\Services\NutritionBillingCalculator;
use Modules\NutritionPractice\Domain\Services\SwissMedicalInvoiceXml;
use Modules\NutritionPractice\Models\BillingDocument;
use Modules\NutritionPractice\Models\BillingProfile;
use Modules\NutritionPractice\Models\CarePackage;
use Modules\NutritionPractice\Models\NutritionRecord;

/**
 * Healthcare billing of the practice, bridged to the invoicing engine.
 * Italy: fees plus the integrative contribution (ENPAB 4 % / ENPAM 2 % as the engine's native fund), VAT exemption under art. 10 n. 18 for healthcare
 * services (natura N4) or standard VAT for wellness services, stamp duty above EUR 77.47 on the exempt amounts, and the Sistema TS health expense
 * (fiscal code, expense type SR/AA, traceable payment flag, patient opposition, protocol, transmission state).
 * Switzerland: tariff 590 services (units of five minutes times the tax point value, VAT exempt) with the XML medical invoice payload and the QR-bill of
 * the invoicing engine.
 */
final class BillingService
{
    /** Funds of the FatturaPA TipoCassa code list by social security fund. */
    private const array FUND_TYPES = ['ENPAB' => 'TC19', 'ENPAM' => 'TC09'];

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly RecordService $records,
        private readonly InvoicingServiceInterface $invoicing,
        private readonly NutritionBillingCalculator $calculator,
        private readonly SwissMedicalInvoiceXml $xml,
    ) {}

    /**
     * The fiscal profile of the company, created from the company country on first use.
     */
    public function profile(): BillingProfile
    {
        $existing = BillingProfile::query()->first();

        if ($existing !== null) {
            return $existing;
        }

        $country = Tenant::query()->whereKey($this->tenantContext->getTenantId())->value('country');

        return BillingProfile::query()->create([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'jurisdiction' => strtoupper((string) $country) === 'CH' ? Jurisdiction::CH->value : Jurisdiction::IT->value,
        ])->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateProfile(array $data): BillingProfile
    {
        $profile = $this->profile();
        $profile->update(Arr::only($data, [
            'jurisdiction', 'practitioner_category', 'cassa_rate_override', 'wellness_vat_rate', 'bollo_charged_to_patient', 'sistema_ts_enabled',
            'professional_register_number', 'zsr_number', 'gln', 'canton', 'tax_point_value',
        ]));

        return $profile->refresh();
    }

    /**
     * The tariff 590 catalogue with the descriptions of the active language.
     *
     * @return list<array{code: string, units: int, description: string}>
     */
    public function tariffCatalog(): array
    {
        $catalog = [];

        foreach ((array) config('nutrition_practice.switzerland.tariff_590') as $code => $service) {
            $catalog[] = ['code' => (string) $code, 'units' => (int) $service['units'], 'description' => (string) __('nutrition_practice.tariff.'.$service['label'])];
        }

        return $catalog;
    }

    /**
     * @throws NutritionException document_not_found
     */
    public function document(string $id): BillingDocument
    {
        return BillingDocument::query()->find($id) ?? throw NutritionException::because('document_not_found', [], 404);
    }

    /**
     * @return Collection<int, BillingDocument>
     *
     * @throws NutritionException record_not_found
     */
    public function documents(string $recordId): Collection
    {
        $this->records->find($recordId);

        return BillingDocument::query()->where('nutrition_record_id', $recordId)->orderByDesc('created_at')->get();
    }

    /**
     * The bill without creating anything: lines, totals, VAT treatment, stamp duty, social security and (Italy) the Sistema TS applicability.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     *
     * @throws NutritionException record_not_found, package_not_found, no_billable_lines, tariff_code_unknown
     */
    public function preview(string $recordId, array $data): array
    {
        $record = $this->records->find($recordId);

        return $this->build($record, $this->profile(), $data);
    }

    /**
     * Creates the invoice through the invoicing engine and, in Italy, the Sistema TS health expense of the healthcare services of a private patient.
     *
     * @param  array<string, mixed>  $data
     *
     * @throws NutritionException record_not_found, customer_required, package_not_found, package_already_invoiced, no_billable_lines, tariff_code_unknown, swiss_profile_incomplete
     */
    public function invoice(string $recordId, array $data, ?string $userId): BillingDocument
    {
        return DB::transaction(function () use ($recordId, $data, $userId): BillingDocument {
            $record = NutritionRecord::query()->whereKey($recordId)->lockForUpdate()->first() ?? throw NutritionException::because('record_not_found', [], 404);

            if ($record->customer_id === null) {
                throw NutritionException::because('customer_required');
            }

            $profile = $this->profile();
            $packageId = isset($data['care_package_id']) ? (string) $data['care_package_id'] : null;

            if ($packageId !== null && empty($data['lines']) && empty($data['services']) && BillingDocument::query()->where('care_package_id', $packageId)->where('kind', BillingDocumentKind::INVOICE->value)->exists()) {
                throw NutritionException::because('package_already_invoiced');
            }

            $bill = $this->build($record, $profile, $data);
            $swiss = $bill['jurisdiction'] === Jurisdiction::CH->value;

            if ($swiss && ($profile->zsr_number === null || $profile->gln === null)) {
                throw NutritionException::because('swiss_profile_incomplete');
            }

            $invoice = $this->invoicing->createInvoice($this->header($record, $profile, $bill, $userId), $this->items($bill));
            $health = $swiss ? null : $this->registerHealthExpense($record, $profile, $bill, (string) $invoice->id, (string) $invoice->invoice_number, (bool) ($data['payment_traceable'] ?? false));

            return BillingDocument::query()->create([
                'tenant_id' => (string) $record->tenant_id,
                'nutrition_record_id' => (string) $record->id,
                'care_package_id' => $packageId,
                'kind' => BillingDocumentKind::INVOICE->value,
                'jurisdiction' => $bill['jurisdiction'],
                'service_kind' => $swiss ? null : $bill['service_kind'],
                'currency' => $bill['currency'],
                'net_amount' => $this->amount($bill['net_cents']),
                'social_security_amount' => $this->amount($bill['social_security_cents'] ?? 0),
                'vat_amount' => $this->amount($bill['vat_cents']),
                'stamp_duty_amount' => $this->amount($bill['stamp_duty_cents'] ?? 0),
                'total_amount' => $this->amount($bill['total_cents']),
                'breakdown' => $bill,
                'invoice_id' => (string) $invoice->id,
                'health_expense_id' => $health?->id,
                'transmission_status' => $this->transmissionStatus($record, $profile, $bill, $health)->value,
                'payment_traceable' => (bool) ($data['payment_traceable'] ?? false),
                'xml_payload' => $swiss ? $this->swissXml($record, $profile, $bill, (string) $invoice->invoice_number) : null,
                'created_by' => $userId,
            ]);
        });
    }

    /**
     * Records the outcome of the Sistema TS transmission of an invoice (protocol of the receipt, or the rejection).
     *
     * @throws NutritionException document_not_found, transmission_not_applicable
     */
    public function recordTransmission(string $documentId, bool $accepted, ?string $protocol): BillingDocument
    {
        $document = $this->document($documentId);

        if (! in_array($document->transmission_status, [TransmissionStatus::PENDING, TransmissionStatus::REJECTED], true)) {
            throw NutritionException::because('transmission_not_applicable');
        }

        $document->update(['transmission_status' => ($accepted ? TransmissionStatus::TRANSMITTED : TransmissionStatus::REJECTED)->value, 'transmission_protocol' => $accepted ? $protocol : null]);

        return $document->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function build(NutritionRecord $record, BillingProfile $profile, array $data): array
    {
        return $profile->jurisdiction === Jurisdiction::CH ? $this->buildSwiss($profile, $data) : $this->buildItalian($record, $profile, $data);
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function buildItalian(NutritionRecord $record, BillingProfile $profile, array $data): array
    {
        $fees = [];

        foreach ((array) ($data['lines'] ?? []) as $line) {
            $fees[] = ['description' => (string) $line['description'], 'amount_cents' => (int) round((float) $line['amount'] * 100)];
        }

        if ($fees === [] && isset($data['care_package_id'])) {
            $package = CarePackage::query()->where('nutrition_record_id', $record->id)->find((string) $data['care_package_id']) ?? throw NutritionException::because('package_not_found', [], 404);
            $fees[] = ['description' => $package->name, 'amount_cents' => (int) round((float) $package->total_price * 100)];
        }

        $fees = array_values(array_filter($fees, static fn (array $fee): bool => $fee['amount_cents'] > 0));

        if ($fees === []) {
            throw NutritionException::because('no_billable_lines');
        }

        $kind = ServiceKind::tryFrom((string) ($data['service_kind'] ?? '')) ?? ServiceKind::HEALTHCARE;
        $category = $record->practitioner_category->value;
        $fund = (array) config('nutrition_practice.italy.social_security.'.$category);
        $rate = $profile->cassa_rate_override !== null ? (float) $profile->cassa_rate_override : (float) ($fund['rate'] ?? 0);
        $vatRate = $profile->wellness_vat_rate !== null ? (float) $profile->wellness_vat_rate : (float) config('nutrition_practice.italy.vat_rate');
        $stamp = (array) config('nutrition_practice.italy.stamp_duty');

        $bill = $this->calculator->italian(
            $fees,
            $kind,
            $rate,
            $vatRate,
            ['threshold_cents' => (int) round((float) $stamp['threshold'] * 100), 'amount_cents' => (int) round((float) $stamp['amount'] * 100)],
            $profile->bollo_charged_to_patient,
            (string) config('nutrition_practice.italy.healthcare_vat_nature'),
        );

        $healthcare = $kind === ServiceKind::HEALTHCARE;

        return $bill + [
            'currency' => 'EUR',
            'social_security_fund' => $rate > 0 ? ($fund['fund'] ?? 'CASSA') : null,
            'legal_reference' => $healthcare ? (string) config('nutrition_practice.italy.healthcare_legal_reference') : null,
            'sistema_ts' => [
                'applicable' => $healthcare && $profile->sistema_ts_enabled,
                'expense_type' => (string) config('nutrition_practice.italy.sistema_ts.'.($healthcare ? 'healthcare_expense_type' : 'other_expense_type')),
                'opposition' => $record->sistema_ts_opt_out,
            ],
        ];
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function buildSwiss(BillingProfile $profile, array $data): array
    {
        $catalog = (array) config('nutrition_practice.switzerland.tariff_590');
        $services = [];

        foreach ((array) ($data['services'] ?? []) as $service) {
            $code = (string) $service['code'];

            if (! isset($catalog[$code])) {
                throw NutritionException::because('tariff_code_unknown', ['code' => $code]);
            }

            $services[] = [
                'code' => $code,
                'description' => (string) __('nutrition_practice.tariff.'.$catalog[$code]['label']),
                'units' => (int) ($service['units'] ?? $catalog[$code]['units']),
                'quantity' => (int) ($service['quantity'] ?? 1),
            ];
        }

        if ($services === []) {
            throw NutritionException::because('no_billable_lines');
        }

        $value = $profile->tax_point_value !== null ? (float) $profile->tax_point_value : (float) config('nutrition_practice.switzerland.default_tax_point_value');
        $bill = $this->calculator->swiss($services, $value);

        return $bill + [
            'currency' => (string) config('nutrition_practice.switzerland.currency'),
            'zsr_number' => $profile->zsr_number,
            'gln' => $profile->gln,
            'canton' => $profile->canton,
            'service_kind' => ServiceKind::HEALTHCARE->value,
        ];
    }

    /**
     * @param  array<string, mixed>  $bill
     * @return array<string, mixed>
     */
    private function header(NutritionRecord $record, BillingProfile $profile, array $bill, ?string $userId): array
    {
        $header = [
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'contact_id' => (string) $record->customer_id,
            'invoice_type' => 'standard',
            'document_type' => 'TD01',
            'date' => now()->toDateString(),
            'currency' => $bill['currency'],
            'jurisdiction' => $bill['jurisdiction'],
            'notes' => $record->record_code,
            'created_by' => $userId,
        ];

        if ($bill['jurisdiction'] === Jurisdiction::CH->value) {
            return $header;
        }

        if ($bill['vat_nature'] !== null) {
            $header['vat_nature'] = $bill['vat_nature'];
        }

        if ($bill['social_security_cents'] > 0 && $bill['social_security_fund'] !== null) {
            $header += [
                'fund_enabled' => true,
                'fund_type' => self::FUND_TYPES[$bill['social_security_fund']] ?? 'TC22',
                'fund_percent' => $bill['social_security_rate'],
                'fund_vat_rate' => $bill['vat_rate'],
            ];
        }

        $header['stamp_duty_charged_to_customer'] = $profile->bollo_charged_to_patient;

        return $header;
    }

    /**
     * @param  array<string, mixed>  $bill
     * @return list<array<string, mixed>>
     */
    private function items(array $bill): array
    {
        if ($bill['jurisdiction'] === Jurisdiction::CH->value) {
            return array_map(static fn (array $line): array => [
                'description' => $line['code'].' — '.$line['description'],
                'quantity' => $line['quantity'],
                'unit_price' => round($line['amount_cents'] / 100 / max(1, $line['quantity']), 2),
                'tax_rate' => 0.0,
            ], $bill['lines']);
        }

        $items = [];

        foreach ($bill['lines'] as $line) {
            // The integrative contribution travels as the native fund of the invoice, not as a line.
            if ($line['code'] === 'social_security_contribution') {
                continue;
            }

            $items[] = ['description' => $line['description'], 'quantity' => 1, 'unit_price' => round($line['amount_cents'] / 100, 2), 'tax_rate' => $line['tax_rate']]
                + ($bill['vat_nature'] !== null ? ['natura' => $bill['vat_nature']] : []);
        }

        return $items;
    }

    /**
     * Sistema TS: the healthcare services billed to a private individual in Italy become a health expense row (the patient opposition keeps it out of
     * the transmission).
     *
     * @param  array<string, mixed>  $bill
     */
    private function registerHealthExpense(NutritionRecord $record, BillingProfile $profile, array $bill, string $invoiceId, string $number, bool $traceable): ?HealthExpense
    {
        if (! $bill['sistema_ts']['applicable']) {
            return null;
        }

        $contact = $record->customer;
        $fiscalCode = trim((string) $contact?->fiscal_code);

        if ($contact === null || $fiscalCode === '' || trim((string) $contact->vat_number) !== '') {
            return null;
        }

        return HealthExpense::query()->create([
            'tenant_id' => (string) $record->tenant_id,
            'document_type' => 'sales_invoice',
            'document_id' => $invoiceId,
            'document_kind' => (string) config('nutrition_practice.italy.sistema_ts.document_kind'),
            'document_number' => mb_substr($number, 0, 40),
            'issue_date' => now()->toDateString(),
            'payment_date' => now()->toDateString(),
            'expense_type' => $bill['sistema_ts']['expense_type'],
            'amount' => round($bill['total_cents'] / 100, 2),
            'tax_rate' => $bill['vat_rate'],
            'vat_nature' => $bill['vat_nature'],
            'patient_fiscal_code' => $fiscalCode,
            'patient_opposition' => $record->sistema_ts_opt_out,
            'payment_traceable' => $traceable,
        ]);
    }

    /**
     * @param  array<string, mixed>  $bill
     */
    private function transmissionStatus(NutritionRecord $record, BillingProfile $profile, array $bill, ?HealthExpense $health): TransmissionStatus
    {
        if ($health === null) {
            return TransmissionStatus::NOT_APPLICABLE;
        }

        return $record->sistema_ts_opt_out ? TransmissionStatus::OPPOSED : TransmissionStatus::PENDING;
    }

    /**
     * @param  array<string, mixed>  $bill
     */
    private function swissXml(NutritionRecord $record, BillingProfile $profile, array $bill, string $number): string
    {
        return $this->xml->generate([
            'invoice_number' => $number,
            'date' => now()->toDateString(),
            'currency' => $bill['currency'],
            'namespace' => (string) config('nutrition_practice.switzerland.xml_namespace'),
            'provider' => [
                'name' => (string) Tenant::query()->whereKey($this->tenantContext->getTenantId())->value('legal_name'),
                'zsr' => $profile->zsr_number,
                'gln' => $profile->gln,
                'canton' => $profile->canton,
            ],
            'patient' => ['name' => $record->patient_name, 'birth_date' => $record->birth_date->toDateString(), 'sex' => $record->biological_sex->value],
            'services' => array_map(static fn (array $line): array => [
                'code' => $line['code'], 'description' => $line['description'], 'quantity' => $line['quantity'], 'tax_points' => $line['tax_points'],
                'tax_point_value' => $bill['tax_point_value'], 'amount' => $line['amount_cents'] / 100,
            ], $bill['lines']),
            'total' => $bill['total_cents'] / 100,
        ]);
    }

    private function amount(int $cents): string
    {
        return number_format($cents / 100, 2, '.', '');
    }
}
