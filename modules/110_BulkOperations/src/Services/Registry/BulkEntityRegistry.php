<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Registry;

use App\Models\ChartOfAccount;
use App\Models\Contact;
use App\Models\EmployeeProfile;
use App\Models\Invoice;
use App\Models\PaymentTerm;
use App\Models\Product;
use App\Models\ProductCategory;
use App\Models\User;
use App\Models\VatCode;
use App\Models\Warehouse;
use InvalidArgumentException;
use Modules\AssetManagement\Models\Asset;
use Modules\BulkOperations\Domain\Enums\BulkFieldType as T;
use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;
use Modules\BulkOperations\Domain\Registry\BulkFieldDefinition as F;
use Modules\GeneralLedger\Models\JournalEntry;

/**
 * Central, extensible registry of every business entity the bulk engine can import, export and update. Another module adds an entity with
 * {@see register()} from its service provider; the definitions below cover the core domain.
 */
final class BulkEntityRegistry
{
    /**
     * @var array<string, BulkEntityDefinition>
     */
    private array $entities = [];

    public function __construct()
    {
        foreach ($this->coreDefinitions() as $definition) {
            $this->register($definition);
        }
    }

    public function register(BulkEntityDefinition $definition): void
    {
        $this->entities[$definition->key] = $definition;
    }

    public function has(string $key): bool
    {
        return isset($this->entities[$key]);
    }

    public function get(string $key): BulkEntityDefinition
    {
        return $this->entities[$key] ?? throw new InvalidArgumentException("Unknown bulk entity [{$key}].");
    }

    /**
     * @return array<string, BulkEntityDefinition>
     */
    public function all(): array
    {
        return $this->entities;
    }

    /**
     * @return list<string>
     */
    public function keys(): array
    {
        return array_keys($this->entities);
    }

    /**
     * @return list<BulkEntityDefinition>
     */
    private function coreDefinitions(): array
    {
        return [
            $this->contacts('customers', 'customer'),
            $this->contacts('suppliers', 'supplier'),
            new BulkEntityDefinition(
                key: 'products',
                model: Product::class,
                fields: [
                    new F('sku', T::String, required: true, maxLength: 100, example: 'SKU-001'),
                    new F('barcode', T::String, maxLength: 100, example: '7612345678900'),
                    new F('name', T::String, required: true, maxLength: 255, example: 'Consulting hour'),
                    new F('description', T::String, example: 'Hourly consulting'),
                    new F('unit_measure', T::String, maxLength: 20, example: 'PZ', default: 'PZ'),
                    new F('cost_price', T::Decimal, min: 0, example: '40.00', bulkUpdatable: true),
                    new F('sale_price', T::Decimal, min: 0, example: '80.00', bulkUpdatable: true),
                    new F('tax_rate', T::Decimal, min: 0, max: 100, example: '22', default: '22', bulkUpdatable: true),
                    new F('hs_code', T::String, maxLength: 20, example: '8471.30'),
                    new F('track_inventory', T::Boolean, example: 'true', default: 'true'),
                    new F('is_active', T::Boolean, example: 'true', default: 'true', bulkUpdatable: true),
                    new F('min_stock', T::Decimal, min: 0, example: '5'),
                    new F('country_of_origin', T::String, maxLength: 2, example: 'CH'),
                    new F('net_weight_kg', T::Decimal, min: 0, example: '1.25'),
                    new F('gross_weight_kg', T::Decimal, min: 0, example: '1.40'),
                    new F('category_name', T::Lookup, maxLength: 255, example: 'Services', bulkUpdatable: true, lookup: ['model' => ProductCategory::class, 'match' => 'name', 'target' => 'category_id']),
                ],
                dedupeKeys: ['sku' => ['sku'], 'barcode' => ['barcode'], 'name' => ['name']],
                labelFields: ['sku', 'name'],
                searchFields: ['sku', 'name', 'barcode'],
                qualityChecks: ['price_outlier', 'quantity_outlier'],
            ),
            new BulkEntityDefinition(
                key: 'product_categories',
                model: ProductCategory::class,
                fields: [
                    new F('name', T::String, required: true, maxLength: 255, example: 'Services'),
                    new F('parent_name', T::Lookup, maxLength: 255, example: 'Root', lookup: ['model' => ProductCategory::class, 'match' => 'name', 'target' => 'parent_id']),
                ],
                dedupeKeys: ['name' => ['name']],
            ),
            new BulkEntityDefinition(
                key: 'chart_of_accounts',
                model: ChartOfAccount::class,
                fields: [
                    new F('code', T::String, required: true, maxLength: 30, example: '1000'),
                    new F('name', T::String, required: true, maxLength: 255, example: 'Cash'),
                    new F('type', T::Enum, required: true, example: 'asset', acceptedValues: array_keys(ChartOfAccount::NORMAL_BALANCE), bulkUpdatable: true),
                    new F('standard', T::String, maxLength: 30, example: 'OR'),
                    new F('description', T::String, example: 'Cash on hand'),
                    new F('currency', T::String, maxLength: 3, example: 'CHF'),
                    new F('is_active', T::Boolean, example: 'true', default: 'true', bulkUpdatable: true),
                    new F('is_postable', T::Boolean, example: 'true', bulkUpdatable: true),
                    new F('parent_code', T::Lookup, maxLength: 30, example: '1', lookup: ['model' => ChartOfAccount::class, 'match' => 'code', 'target' => 'parent_account_id']),
                ],
                dedupeKeys: ['code' => ['code']],
                labelFields: ['code', 'name'],
                searchFields: ['code', 'name'],
            ),
            new BulkEntityDefinition(
                key: 'vat_codes',
                model: VatCode::class,
                fields: [
                    new F('code', T::String, required: true, maxLength: 30, example: 'IVA22'),
                    new F('country_iso', T::String, required: true, maxLength: 2, example: 'IT'),
                    new F('rate', T::Decimal, required: true, min: 0, max: 100, example: '22', bulkUpdatable: true),
                    new F('description', T::String, example: 'Standard rate'),
                    new F('nature', T::String, maxLength: 10, example: 'N1'),
                    new F('is_split_payment', T::Boolean, example: 'false', default: 'false'),
                    new F('is_reverse_charge', T::Boolean, example: 'false', default: 'false'),
                    new F('is_active', T::Boolean, example: 'true', default: 'true', bulkUpdatable: true),
                ],
                dedupeKeys: ['code_country' => ['code', 'country_iso']],
                labelFields: ['code'],
                searchFields: ['code', 'description'],
            ),
            new BulkEntityDefinition(
                key: 'payment_terms',
                model: PaymentTerm::class,
                fields: [
                    new F('code', T::String, required: true, maxLength: 30, example: 'NET30'),
                    new F('name', T::String, required: true, maxLength: 255, example: 'Net 30 days'),
                    new F('days', T::Integer, min: 0, max: 365, example: '30', bulkUpdatable: true),
                    new F('end_of_month', T::Boolean, example: 'false', default: 'false'),
                    new F('discount_percent', T::Decimal, min: 0, max: 100, example: '2', bulkUpdatable: true),
                    new F('discount_days', T::Integer, min: 0, max: 365, example: '10'),
                ],
                dedupeKeys: ['code' => ['code']],
                labelFields: ['code', 'name'],
                searchFields: ['code', 'name'],
            ),
            new BulkEntityDefinition(
                key: 'warehouses',
                model: Warehouse::class,
                fields: [
                    new F('code', T::String, required: true, maxLength: 30, example: 'WH-MAIN'),
                    new F('name', T::String, required: true, maxLength: 255, example: 'Main warehouse'),
                    new F('address', T::String, example: 'Via Roma 1'),
                    new F('city', T::String, maxLength: 120, example: 'Lugano'),
                    new F('postal_code', T::PostalCode, maxLength: 10, example: '6900'),
                    new F('country', T::String, maxLength: 2, example: 'CH'),
                    new F('is_active', T::Boolean, example: 'true', default: 'true', bulkUpdatable: true),
                ],
                dedupeKeys: ['code' => ['code']],
                labelFields: ['code', 'name'],
                searchFields: ['code', 'name'],
            ),
            new BulkEntityDefinition(
                key: 'employees',
                model: EmployeeProfile::class,
                fields: [
                    new F('user_email', T::Lookup, required: true, maxLength: 255, example: 'anna.rossi@example.com', filterable: false, lookup: ['model' => User::class, 'match' => 'email', 'target' => 'user_id']),
                    new F('job_title', T::String, maxLength: 120, example: 'Accountant', bulkUpdatable: true),
                    new F('department', T::String, maxLength: 120, example: 'Finance', bulkUpdatable: true),
                    new F('hire_date', T::Date, example: '2026-01-15'),
                    new F('termination_date', T::Date, example: ''),
                    new F('base_salary', T::Decimal, min: 0, example: '65000.00', bulkUpdatable: true),
                    new F('currency', T::String, maxLength: 3, example: 'CHF'),
                    new F('inps_code', T::String, maxLength: 40, example: ''),
                    new F('is_cross_border_commuter', T::Boolean, example: 'false', default: 'false'),
                ],
                dedupeKeys: ['user_email' => ['user_email']],
                labelFields: ['job_title', 'department'],
                searchFields: ['job_title', 'department'],
            ),
            new BulkEntityDefinition(
                key: 'assets',
                model: Asset::class,
                importable: false,
                fields: [
                    new F('asset_number', T::String, maxLength: 60, example: 'FA-0001'),
                    new F('name', T::String, maxLength: 255, example: 'Laptop'),
                    new F('serial_number', T::String, maxLength: 120, example: 'SN-123'),
                    new F('status', T::String, maxLength: 30, example: 'in_service'),
                    new F('acquisition_date', T::Date, example: '2026-01-10'),
                    new F('currency', T::String, maxLength: 3, example: 'CHF'),
                    new F('acquisition_cost', T::Decimal, example: '1500.00'),
                    new F('carrying_amount', T::Decimal, example: '1200.00'),
                    new F('useful_life_years', T::Integer, example: '5'),
                ],
                dedupeKeys: ['asset_number' => ['asset_number']],
                labelFields: ['asset_number', 'name'],
                searchFields: ['asset_number', 'name', 'serial_number'],
            ),
            new BulkEntityDefinition(
                key: 'invoices',
                model: Invoice::class,
                importable: false,
                fields: [
                    new F('invoice_number', T::String, example: '2026/0001'),
                    new F('invoice_type', T::String, example: 'sales'),
                    new F('date', T::Date, example: '2026-03-01'),
                    new F('due_date', T::Date, example: '2026-03-31'),
                    new F('currency', T::String, maxLength: 3, example: 'CHF'),
                    new F('total_net', T::Decimal, example: '100.00'),
                    new F('total_tax', T::Decimal, example: '8.10'),
                    new F('total_gross', T::Decimal, example: '108.10'),
                    new F('payment_status', T::String, example: 'unpaid'),
                    new F('status', T::String, example: 'issued'),
                    new F('notes', T::String, example: ''),
                ],
                dedupeKeys: ['invoice_number' => ['invoice_number']],
                labelFields: ['invoice_number'],
                searchFields: ['invoice_number'],
            ),
            new BulkEntityDefinition(
                key: 'journal_entries',
                model: JournalEntry::class,
                importable: false,
                fields: [
                    new F('entry_number', T::String, example: 'JE-0001'),
                    new F('posting_date', T::Date, example: '2026-03-01'),
                    new F('document_date', T::Date, example: '2026-03-01'),
                    new F('journal_type', T::String, example: 'general'),
                    new F('description', T::String, example: 'Opening balance'),
                    new F('status', T::String, example: 'posted'),
                    new F('total_amount', T::Decimal, example: '1000.00'),
                ],
                dedupeKeys: ['entry_number' => ['entry_number']],
                labelFields: ['entry_number', 'description'],
                searchFields: ['entry_number', 'description'],
            ),
        ];
    }

    private function contacts(string $key, string $type): BulkEntityDefinition
    {
        return new BulkEntityDefinition(
            key: $key,
            model: Contact::class,
            fields: [
                new F('company_name', T::String, maxLength: 255, example: 'Rossi SA'),
                new F('first_name', T::String, maxLength: 120, example: 'Anna'),
                new F('last_name', T::String, maxLength: 120, example: 'Rossi'),
                new F('email', T::Email, maxLength: 255, example: 'info@rossi.example'),
                new F('phone', T::Phone, maxLength: 40, example: '+41 91 123 45 67'),
                new F('country', T::String, maxLength: 2, example: 'CH', default: 'IT', bulkUpdatable: true),
                new F('vat_number', T::Vat, maxLength: 30, example: 'IT01234567890'),
                new F('uid_number', T::Vat, maxLength: 30, example: 'CHE-123.456.789'),
                new F('fiscal_code', T::FiscalCode, maxLength: 20, example: 'RSSMRA80A01H501U'),
                new F('sdi_code', T::String, maxLength: 7, example: '0000000'),
                new F('pec', T::Email, maxLength: 255, example: 'rossi@pec.example'),
                new F('iban', T::Iban, maxLength: 34, example: 'CH9300762011623852957', filterable: false),
                new F('qr_iban', T::Iban, maxLength: 34, example: 'CH4431999123000889012', filterable: false),
                new F('payment_terms_days', T::Integer, min: 0, max: 365, example: '30', default: '30', bulkUpdatable: true),
                new F('payment_term_code', T::Lookup, maxLength: 30, example: 'NET30', bulkUpdatable: true, lookup: ['model' => PaymentTerm::class, 'match' => 'code', 'target' => 'payment_term_id']),
            ],
            dedupeKeys: [
                'vat_number' => ['vat_number'],
                'fiscal_code' => ['fiscal_code'],
                'uid_number' => ['uid_number'],
                'email' => ['email'],
                'name_country' => ['company_name', 'country'],
            ],
            fixedAttributes: ['type' => $type],
            atLeastOne: ['company_name', 'last_name'],
            labelFields: ['company_name', 'last_name', 'first_name'],
            searchFields: ['company_name', 'last_name', 'first_name', 'email', 'vat_number'],
            qualityChecks: ['missing_fiscal_identifier', 'invalid_iban', 'invalid_vat', 'invalid_fiscal_code'],
        );
    }
}
