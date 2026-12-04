<?php

declare(strict_types=1);

namespace Modules\Customs\Services;

use App\Actions\Customs\EvaluateCustomsOriginAction;
use App\DTOs\CustomsOriginEvaluation;
use App\Enums\CustomsOriginType;
use App\Models\Contact;
use App\Models\ContactAddress;
use App\Models\Invoice;
use App\Models\InvoiceItem;
use App\Models\Product;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\Customs\Enums\OriginCertificateStatus;
use Modules\Customs\Enums\OriginCertificateType;
use Modules\Customs\Enums\OriginCriterion;
use Modules\Customs\Exceptions\CustomsException;
use Modules\Customs\Models\CustomsDeclaration;
use Modules\Customs\Models\CustomsOriginCertificate;
use Modules\Customs\Models\CustomsOriginCertificateLine;
use Modules\Customs\Models\CustomsSettings;

/**
 * Preferential origin certificates (EUR.1, EUR-MED, A.TR) of the company. A certificate is generated from an invoice with the
 * origin evaluation the invoice declaration already uses ({@see EvaluateCustomsOriginAction}): the agreement that covers the
 * exporter and the importer country decides which certificate types are possible, and the invoice lines marked preferential become
 * the goods lines. A certificate is a legal document: it is never edited or deleted, only cancelled or replaced by a new one.
 */
final class OriginCertificateService
{
    /** Validity of a movement certificate from its issue (Protocol 3 of the CH-EU agreement and the A.TR rules: four months). */
    public const int ValidityMonths = 4;

    public function __construct(private readonly EvaluateCustomsOriginAction $origin) {}

    /**
     * What can be issued for an invoice: the evaluation, the certificate types the agreement allows and the goods lines proposed.
     *
     * @return array{evaluation: array<string, mixed>, allowed_types: list<string>, lines: list<array<string, mixed>>, missing_hs_codes: int}
     */
    public function eligibility(Invoice $invoice): array
    {
        $evaluation = $this->origin->execute($invoice);
        $lines = $this->proposedLines($invoice, $evaluation);

        return [
            'evaluation' => $evaluation->toArray(),
            'allowed_types' => array_values(array_map(
                static fn (OriginCertificateType $type): string => $type->value,
                array_filter(OriginCertificateType::cases(), fn (OriginCertificateType $type): bool => $this->allows($type, $evaluation)),
            )),
            'lines' => $lines,
            'missing_hs_codes' => count(array_filter($lines, static fn (array $line): bool => $line['hs_code'] === null)),
        ];
    }

    /**
     * Issues a certificate for an invoice.
     *
     * @param  array<string, mixed>  $data  invoice_id, certificate_type, issuing_authority and, optionally, declaration_id, issuing_place,
     *                                      issued_on, certificate_number, transport_details, remarks and lines (per invoice item overrides)
     *
     * @throws CustomsException when the agreement does not allow the type, the invoice has no preferential line, a line has no tariff code
     *                          or the invoice already has a valid certificate of the type
     */
    public function issue(array $data, ?string $actorId): CustomsOriginCertificate
    {
        /** @var Invoice $invoice */
        $invoice = Invoice::query()->with('items')->findOrFail($data['invoice_id']);
        $type = OriginCertificateType::from((string) $data['certificate_type']);
        $evaluation = $this->origin->execute($invoice);

        if (! $this->allows($type, $evaluation)) {
            throw new CustomsException($evaluation->agreement === null
                ? 'No free trade agreement covers the exporter and the importer country of this invoice.'
                : "The agreement {$evaluation->agreement->code} does not provide the {$type->proofCode()} certificate.");
        }

        $declaration = isset($data['declaration_id']) ? CustomsDeclaration::query()->findOrFail((string) $data['declaration_id']) : null;
        $overrides = [];

        foreach ((array) ($data['lines'] ?? []) as $override) {
            $overrides[(string) $override['invoice_item_id']] = (array) $override;
        }

        $lines = $this->proposedLines($invoice, $evaluation, $overrides);

        if ($lines === []) {
            throw new CustomsException('The invoice has no line marked as preferential origin.');
        }

        $missing = array_values(array_filter($lines, static fn (array $line): bool => $line['hs_code'] === null));

        if ($missing !== []) {
            throw new CustomsException('A tariff code is missing on: '.implode(', ', array_map(static fn (array $line): string => mb_substr((string) $line['description'], 0, 40), $missing)).'.');
        }

        $duplicate = CustomsOriginCertificate::query()
            ->where('invoice_id', $invoice->id)
            ->where('certificate_type', $type->value)
            ->where('status', OriginCertificateStatus::Issued->value)
            ->exists();

        if ($duplicate) {
            throw new CustomsException("The invoice already has a valid {$type->proofCode()} certificate: replace or cancel it first.");
        }

        $issuedOn = isset($data['issued_on']) ? Carbon::parse((string) $data['issued_on'])->startOfDay() : Carbon::today();
        $settings = CustomsSettings::query()->first();
        $consignee = Contact::withoutGlobalScopes()->whereKey($invoice->contact_id)->first();

        return DB::transaction(function () use ($data, $invoice, $type, $evaluation, $declaration, $lines, $issuedOn, $settings, $consignee, $actorId): CustomsOriginCertificate {
            $certificate = CustomsOriginCertificate::create([
                'tenant_id' => $invoice->tenant_id,
                'certificate_type' => $type->value,
                'certificate_number' => $data['certificate_number'] ?? $this->nextNumber($type, $issuedOn),
                'status' => OriginCertificateStatus::Issued->value,
                'invoice_id' => $invoice->id,
                'declaration_id' => $declaration?->id,
                'free_trade_agreement_id' => $evaluation->agreement?->id,
                'agreement_code' => $evaluation->agreement?->code,
                'exporter_name' => (string) ($invoice->tenant->legal_name ?? $invoice->tenant?->name),
                'exporter_address' => $this->exporterAddress($settings),
                'exporter_country' => $evaluation->exporterCountry,
                'exporter_identifier' => $evaluation->authorizationNumber ?? $settings->trader_identification_number ?? $invoice->tenant->eori_number ?? $invoice->tenant?->uid_number,
                'consignee_name' => $this->consigneeName($consignee),
                'consignee_address' => $this->consigneeAddress($consignee),
                'consignee_country' => $evaluation->importerCountry,
                'origin_country' => $evaluation->exporterCountry,
                'destination_country' => $evaluation->importerCountry,
                'transport_details' => $data['transport_details'] ?? null,
                'remarks' => $data['remarks'] ?? null,
                'invoice_number' => $invoice->invoice_number,
                'invoice_date' => $invoice->date,
                'currency' => $invoice->currency,
                'issuing_authority' => (string) $data['issuing_authority'],
                'issuing_place' => $data['issuing_place'] ?? null,
                'issued_on' => $issuedOn,
                'valid_from' => $issuedOn,
                'valid_until' => $issuedOn->copy()->addMonths(self::ValidityMonths),
                'evaluation' => $evaluation->toArray(),
                'created_by' => $actorId,
            ]);

            $this->storeLines($certificate, $lines);

            return $certificate->load('lines');
        });
    }

    /**
     * Withdraws a valid certificate (for example when the goods are not exported).
     *
     * @throws CustomsException when the certificate is not valid any more
     */
    public function cancel(CustomsOriginCertificate $certificate, string $reason): CustomsOriginCertificate
    {
        return DB::transaction(function () use ($certificate, $reason): CustomsOriginCertificate {
            $locked = $this->lockIssued($certificate);
            $locked->update([
                'status' => OriginCertificateStatus::Cancelled->value,
                'cancelled_at' => Carbon::now(),
                'cancellation_reason' => $reason,
            ]);

            return $locked->refresh()->load('lines');
        });
    }

    /**
     * Replaces a valid certificate with a new one that copies its goods (a duplicate, or a correction of the details); the old one
     * becomes `replaced` and points to the new one.
     *
     * @param  array<string, mixed>  $data  reason and, optionally, issuing_authority, issuing_place, issued_on, transport_details, remarks
     *
     * @throws CustomsException when the certificate is not valid any more
     */
    public function replace(CustomsOriginCertificate $certificate, array $data, ?string $actorId): CustomsOriginCertificate
    {
        return DB::transaction(function () use ($certificate, $data, $actorId): CustomsOriginCertificate {
            $old = $this->lockIssued($certificate);
            $type = OriginCertificateType::from($old->certificate_type);
            $issuedOn = isset($data['issued_on']) ? Carbon::parse((string) $data['issued_on'])->startOfDay() : Carbon::today();

            $copy = CustomsOriginCertificate::create([
                ...$old->only([
                    'tenant_id', 'certificate_type', 'invoice_id', 'declaration_id', 'free_trade_agreement_id', 'agreement_code', 'exporter_name', 'exporter_address',
                    'exporter_country', 'exporter_identifier', 'consignee_name', 'consignee_address', 'consignee_country', 'origin_country', 'destination_country',
                    'invoice_number', 'invoice_date', 'currency', 'evaluation',
                ]),
                'certificate_number' => $this->nextNumber($type, $issuedOn),
                'status' => OriginCertificateStatus::Issued->value,
                'transport_details' => array_key_exists('transport_details', $data) ? $data['transport_details'] : $old->transport_details,
                'remarks' => array_key_exists('remarks', $data) ? $data['remarks'] : $old->remarks,
                'issuing_authority' => (string) ($data['issuing_authority'] ?? $old->issuing_authority),
                'issuing_place' => array_key_exists('issuing_place', $data) ? $data['issuing_place'] : $old->issuing_place,
                'issued_on' => $issuedOn,
                'valid_from' => $issuedOn,
                'valid_until' => $issuedOn->copy()->addMonths(self::ValidityMonths),
                'replaces_id' => $old->id,
                'created_by' => $actorId,
            ]);

            $this->storeLines($copy, $old->lines->map(static fn (CustomsOriginCertificateLine $line): array => $line->only([
                'invoice_item_id', 'description', 'hs_code', 'origin_criterion', 'origin_criterion_detail', 'country_of_origin', 'quantity', 'unit', 'gross_weight_kg', 'value',
            ]))->all());

            $old->update([
                'status' => OriginCertificateStatus::Replaced->value,
                'replaced_by_id' => $copy->id,
                'cancelled_at' => Carbon::now(),
                'cancellation_reason' => (string) $data['reason'],
            ]);

            return $copy->load('lines');
        });
    }

    /**
     * Whether the agreement (or the customs union) of the evaluation provides the certificate type.
     */
    private function allows(OriginCertificateType $type, CustomsOriginEvaluation $evaluation): bool
    {
        if ($type->coveredByCustomsUnion($evaluation->importerCountry)) {
            return true;
        }

        return $evaluation->agreement !== null && in_array($type->proofCode(), (array) $evaluation->agreement->proof_types, true);
    }

    /**
     * The preferential lines of the invoice as certificate lines. The tariff code comes from the invoice line, then from the product;
     * the origin criterion is P (wholly obtained) when the goods originate in the exporter country and W (processed) otherwise,
     * unless the caller states it.
     *
     * @param  array<string, array<string, mixed>>  $overrides  by invoice item id
     * @return list<array<string, mixed>>
     */
    private function proposedLines(Invoice $invoice, CustomsOriginEvaluation $evaluation, array $overrides = []): array
    {
        $items = $invoice->items->filter(static fn (InvoiceItem $item): bool => $item->origin_type === CustomsOriginType::Preferential->value)->values();
        $products = Product::query()->whereIn('id', $items->pluck('product_id')->filter()->all())->get()->keyBy('id');
        $lines = [];

        foreach ($items as $item) {
            $override = $overrides[(string) $item->id] ?? [];
            $product = $item->product_id !== null ? $products->get($item->product_id) : null;
            $hs = $this->clean($override['hs_code'] ?? $item->taric_code ?? $product->taric_code ?? $product?->hs_code);
            $country = strtoupper((string) ($item->country_of_origin ?? '')) ?: null;
            $weight = isset($override['gross_weight_kg'])
                ? (string) $override['gross_weight_kg']
                : ($product?->gross_weight_kg !== null ? number_format((float) $product->gross_weight_kg * (float) $item->quantity, 3, '.', '') : null);

            $lines[] = [
                'invoice_item_id' => (string) $item->id,
                'description' => (string) $item->description,
                'hs_code' => $hs,
                'origin_criterion' => (string) ($override['origin_criterion'] ?? ($country === $evaluation->exporterCountry ? OriginCriterion::WhollyObtained->value : OriginCriterion::Processed->value)),
                'origin_criterion_detail' => $override['origin_criterion_detail'] ?? null,
                'country_of_origin' => $country,
                'quantity' => number_format((float) $item->quantity, 4, '.', ''),
                'unit' => $product?->unit_measure,
                'gross_weight_kg' => $weight,
                'value' => number_format((float) $item->line_total, 2, '.', ''),
            ];
        }

        return $lines;
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     */
    private function storeLines(CustomsOriginCertificate $certificate, array $lines): void
    {
        foreach ($lines as $index => $line) {
            CustomsOriginCertificateLine::create([
                ...$line,
                'tenant_id' => $certificate->tenant_id,
                'certificate_id' => $certificate->id,
                'line_number' => $index + 1,
            ]);
        }
    }

    private function lockIssued(CustomsOriginCertificate $certificate): CustomsOriginCertificate
    {
        /** @var CustomsOriginCertificate $locked */
        $locked = CustomsOriginCertificate::query()->whereKey($certificate->id)->lockForUpdate()->firstOrFail();

        if (! $locked->isIssued()) {
            throw new CustomsException("The certificate is {$locked->status}: only a valid certificate can be cancelled or replaced.");
        }

        return $locked;
    }

    /**
     * PREFIX-YYYY-00001, counted per company, type and year over every certificate ever issued (none is deleted).
     */
    private function nextNumber(OriginCertificateType $type, Carbon $issuedOn): string
    {
        $prefix = $type->numberPrefix().'-'.$issuedOn->format('Y').'-';
        $last = CustomsOriginCertificate::query()
            ->where('certificate_number', 'like', $prefix.'%')
            ->pluck('certificate_number')
            ->map(static fn (string $number): int => (int) substr($number, strlen($prefix)))
            ->max() ?? 0;

        return $prefix.str_pad((string) ($last + 1), 5, '0', STR_PAD_LEFT);
    }

    private function clean(mixed $code): ?string
    {
        $code = preg_replace('/\s+/', '', trim((string) $code));

        return $code === null || $code === '' ? null : $code;
    }

    private function exporterAddress(?CustomsSettings $settings): ?string
    {
        if ($settings === null) {
            return null;
        }

        $address = trim(implode(', ', array_filter([
            $settings->declarant_street,
            trim($settings->declarant_postal_code.' '.$settings->declarant_city),
            $settings->declarant_country,
        ])));

        return $address === '' ? null : $address;
    }

    private function consigneeName(?Contact $contact): string
    {
        if ($contact === null) {
            return '';
        }

        $name = trim((string) ($contact->company_name ?: $contact->first_name.' '.$contact->last_name));

        return $name;
    }

    private function consigneeAddress(?Contact $contact): ?string
    {
        if ($contact === null) {
            return null;
        }

        /** @var ContactAddress|null $address */
        $address = ContactAddress::withoutGlobalScopes()->where('contact_id', $contact->id)->orderByRaw("CASE WHEN type = 'billing' THEN 0 ELSE 1 END")->first();

        if ($address === null) {
            return null;
        }

        $text = trim(implode(', ', array_filter([
            trim($address->street.' '.$address->house_number),
            trim($address->postal_code.' '.$address->city),
            $address->country,
        ])));

        return $text === '' ? null : $text;
    }
}
