<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Handlers;

use App\Models\Contact;
use Illuminate\Validation\Rule;

/**
 * Bulk import of customers and suppliers. Columns: type, legal_type, company_name, first_name, last_name, email, phone, country, vat_number,
 * fiscal_code. A contact whose VAT number already exists in the tenant is rejected (the import is safe to re-run).
 */
final class ContactImportHandler extends CsvImportHandler
{
    public function type(): string
    {
        return 'import.contacts';
    }

    protected function rules(string $tenantId): array
    {
        return [
            'type' => ['nullable', 'string', 'in:client,customer,supplier,both,lead'],
            'legal_type' => ['nullable', 'string', 'in:company,person'],
            'company_name' => ['required_without:last_name', 'nullable', 'string', 'max:255'],
            'first_name' => ['nullable', 'string', 'max:100'],
            'last_name' => ['required_without:company_name', 'nullable', 'string', 'max:100'],
            'email' => ['nullable', 'email', 'max:255'],
            'phone' => ['nullable', 'string', 'max:50'],
            'country' => ['nullable', 'string', 'regex:/^[A-Za-z]{2}$/'],
            'vat_number' => ['nullable', 'string', 'max:30', Rule::unique('contacts', 'vat_number')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'fiscal_code' => ['nullable', 'string', 'max:30'],
        ];
    }

    protected function uniqueKey(array $row): ?string
    {
        $vat = $row['vat_number'] ?? null;

        return is_string($vat) && $vat !== '' ? mb_strtoupper($vat) : null;
    }

    protected function persist(array $row, string $tenantId): void
    {
        Contact::query()->create([
            ...$row,
            'type' => $row['type'] ?? 'customer',
            'country' => strtoupper((string) ($row['country'] ?? 'IT')),
            'legal_type' => $row['legal_type'] ?? (empty($row['company_name']) ? 'person' : 'company'),
        ]);
    }
}
