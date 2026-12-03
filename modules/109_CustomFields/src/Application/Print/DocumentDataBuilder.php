<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print;

use App\Models\Contact;
use Illuminate\Database\Eloquent\Model;
use Modules\CustomFields\Application\Services\CustomFieldCatalog;
use Modules\CustomFields\Application\Services\CustomFieldPresenter;
use Modules\CustomFields\Application\Services\CustomFieldsDictionary;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;

/**
 * Builds the variables a template reads (document, tenant, customer with its custom fields, lines, totals, payment, qr, branding and the translated labels
 * `t`) from the normalised data the document PDF service already prepares for the standard documents, or from sample data for the designer preview.
 */
final class DocumentDataBuilder
{
    public function __construct(
        private readonly CustomFieldPresenter $presenter,
        private readonly CustomFieldCatalog $catalog,
        private readonly CustomFieldsDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $view  normalised document data of DocumentPdfService
     * @return array<string, mixed>
     */
    public function fromDocument(Model $document, CustomFieldEntity $entity, array $view, string $language): array
    {
        $tenant = $view['tenant'] ?? null;
        $contact = $view['contact'] ?? null;
        $branding = (array) ($view['branding'] ?? []);
        $payment = (array) ($view['payment'] ?? []);
        $company = (array) ($tenant?->settings['preferences']['company'] ?? []);
        $own = $this->presenter->present($entity, $document);

        return [
            '_language' => $language,
            't' => $this->labels($language),
            'document' => [
                'number' => (string) ($view['number'] ?? ''),
                'type' => (string) ($view['type'] ?? ''),
                'date' => $view['date'] ?? null,
                'due_date' => $view['due_date'] ?? null,
                'valid_until' => $view['valid_until'] ?? null,
                'currency' => (string) ($view['currency'] ?? ''),
                'notes' => $view['notes'] ?? null,
                'custom_text' => $view['custom_text'] ?? null,
                'reference' => $document->getAttribute('pa_reference_id') ?? $document->getAttribute('customer_reference') ?? null,
            ],
            'tenant' => [
                'name' => (string) ($tenant?->legal_name ?: $tenant?->name),
                'vat_number' => (string) ($tenant?->vat_number ?: $tenant?->uid_number),
                'fiscal_code' => (string) $tenant?->fiscal_code,
                'iban' => (string) $tenant?->iban,
                'email' => (string) ($company['email'] ?? ''),
                'phone' => (string) ($company['phone'] ?? ''),
                'website' => (string) ($company['website'] ?? ''),
                'address_lines' => (array) ($view['tenant_address_lines'] ?? []),
            ],
            'customer' => $this->customer($contact, (array) ($view['address_lines'] ?? []), (string) ($view['contact_name'] ?? '')),
            'lines' => array_values((array) ($view['lines'] ?? [])),
            'totals' => (array) ($view['totals'] ?? []),
            'payment' => $payment,
            'qr' => is_array($view['qr'] ?? null) ? $view['qr'] : null,
            'custom' => $own['custom_fields_display'] === [] ? (array) $own['custom_fields'] : (array) $own['custom_fields_display'] + (array) $own['custom_fields'],
            'branding' => [
                'logo' => (string) ($branding['logo_data_uri'] ?? ''),
                'primary_color' => $branding['primary_color'] ?? null,
                'secondary_color' => $branding['secondary_color'] ?? null,
                'footer' => (string) ($branding['footer_text'] ?? ''),
            ],
        ];
    }

    /**
     * Sample data of a document type for the live preview of an unsaved template.
     *
     * @return array<string, mixed>
     */
    public function sample(string $documentType, string $language): array
    {
        $lines = [
            ['description' => 'Consulenza / Beratung', 'quantity' => 10, 'unit_price' => 120.0, 'tax_rate' => 22.0, 'discount_percentage' => 0.0, 'line_total' => 1200.0],
            ['description' => 'Licenza software', 'quantity' => 2, 'unit_price' => 450.0, 'tax_rate' => 22.0, 'discount_percentage' => 10.0, 'line_total' => 810.0],
            ['description' => 'Trasporto', 'quantity' => 1, 'unit_price' => 35.0, 'tax_rate' => 8.1, 'discount_percentage' => 0.0, 'line_total' => 35.0],
        ];
        $net = array_sum(array_column($lines, 'line_total'));
        $tax = round(1200 * 0.22 + 810 * 0.22 + 35 * 0.081, 2);
        $customFields = [];

        foreach (CustomFieldEntity::cases() as $entity) {
            foreach ($this->catalog->definitions($entity) as $definition) {
                $customFields[$entity->value][$definition->key] = $definition->label;
            }
        }

        return [
            '_language' => $language,
            't' => $this->labels($language),
            'document' => ['number' => '2027/0042', 'type' => $documentType, 'date' => now()->toDateString(), 'due_date' => now()->addDays(30)->toDateString(), 'valid_until' => now()->addDays(30)->toDateString(), 'currency' => 'CHF', 'notes' => null, 'custom_text' => null, 'reference' => 'PO-1234'],
            'tenant' => ['name' => 'Acme SA', 'vat_number' => 'CHE-123.456.789 IVA', 'fiscal_code' => '', 'iban' => 'CH44 3199 9123 0008 8901 2', 'email' => 'info@acme.example', 'phone' => '+41 91 000 00 00', 'website' => '', 'address_lines' => ['Via Esempio 1', '6900 Lugano']],
            'customer' => ['name' => 'Rossi & Müller GmbH', 'address_lines' => ['Musterstrasse 12', '8000 Zürich', 'CH'], 'vat_number' => 'CHE-987.654.321 MWST', 'fiscal_code' => '', 'email' => 'info@rossi.example', 'phone' => '', 'custom_fields' => $customFields['customer'] ?? [], 'custom_fields_display' => [], 'custom_field_labels' => []],
            'lines' => $lines,
            'totals' => ['net' => $net, 'fund' => 0.0, 'tax' => $tax, 'gross' => round($net + $tax, 2), 'rounding' => 0.0, 'stamp_duty' => 0.0, 'withholding_tax' => 0.0, 'enasarco' => 0.0, 'split_payment' => 0.0, 'due' => round($net + $tax, 2), 'paid' => 0.0, 'balance' => round($net + $tax, 2)],
            'payment' => ['method' => 'Bonifico', 'terms' => '30 giorni', 'bank_name' => 'Banca Esempio', 'iban' => 'CH44 3199 9123 0008 8901 2'],
            'qr' => $documentType === 'invoice' ? [
                'image' => 'data:image/svg+xml;base64,'.base64_encode('<svg xmlns="http://www.w3.org/2000/svg" width="46" height="46"><rect width="46" height="46" fill="#fff"/><rect x="2" y="2" width="14" height="14" fill="#000"/><rect x="30" y="2" width="14" height="14" fill="#000"/><rect x="2" y="30" width="14" height="14" fill="#000"/><rect x="20" y="20" width="6" height="6" fill="#000"/></svg>'),
                'iban' => 'CH44 3199 9123 0008 8901 2', 'reference_type' => 'QRR', 'reference' => '21 00000 00003 13947 14300 09017', 'currency' => 'CHF', 'amount' => '2 045.35',
                'creditor_lines' => ['Acme SA', 'Via Esempio 1', '6900 Lugano'], 'debtor_lines' => ['Rossi & Müller GmbH', 'Musterstrasse 12', '8000 Zürich'], 'message' => '2027/0042',
            ] : null,
            'custom' => $customFields[$documentType] ?? [],
            'branding' => ['logo' => '', 'primary_color' => null, 'secondary_color' => null, 'footer' => ''],
        ];
    }

    /**
     * Labels printed by the blocks (CUSTOM_FIELDS.LBL.<key> of the seeded dictionary) in the language of the document.
     *
     * @return array<string, string>
     */
    public function labels(string $language): array
    {
        $labels = [];

        foreach ($this->dictionary->texts($language) as $key => $text) {
            if (str_starts_with($key, 'CUSTOM_FIELDS.LBL.')) {
                $labels[substr($key, 18)] = $text;
            }
        }

        return $labels;
    }

    /**
     * @param  array<int, string>  $addressLines
     * @return array<string, mixed>
     */
    private function customer(mixed $contact, array $addressLines, string $name): array
    {
        $base = ['name' => $name, 'address_lines' => $addressLines, 'vat_number' => '', 'fiscal_code' => '', 'email' => '', 'phone' => '', 'custom_fields' => [], 'custom_fields_display' => [], 'custom_field_labels' => []];

        if (! $contact instanceof Contact) {
            return $base;
        }

        $present = $this->presenter->present(CustomFieldEntity::Customer, $contact);

        return [
            ...$base,
            'vat_number' => (string) $contact->getAttribute('vat_number'),
            'fiscal_code' => (string) $contact->getAttribute('fiscal_code'),
            'email' => (string) $contact->getAttribute('email'),
            'phone' => (string) $contact->getAttribute('phone'),
            'custom_fields' => (array) $present['custom_fields'],
            'custom_fields_display' => (array) $present['custom_fields_display'],
            'custom_field_labels' => $this->catalog->definitions(CustomFieldEntity::Customer)->pluck('label', 'key')->all(),
        ];
    }
}
