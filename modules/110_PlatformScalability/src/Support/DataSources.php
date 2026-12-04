<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support;

use App\Models\Contact;
use App\Models\Invoice;
use App\Models\Product;

/**
 * The datasets served by the paged, streamed and exported endpoints. Other modules add theirs with register().
 */
final class DataSources
{
    /** @var array<string, DataSource> */
    private array $sources = [];

    public function __construct()
    {
        $this->register(new DataSource(
            'contacts', Contact::class, 'crm',
            ['id', 'type', 'company_name', 'first_name', 'last_name', 'email', 'phone', 'vat_number', 'fiscal_code', 'country', 'created_at'],
            ['company_name', 'last_name', 'email', 'vat_number'],
            ['company_name', 'last_name', 'email', 'created_at'],
            ['type', 'country'],
            'created_at',
        ));
        $this->register(new DataSource(
            'products', Product::class, 'inventory',
            ['id', 'sku', 'barcode', 'name', 'unit_measure', 'cost_price', 'sale_price', 'tax_rate', 'is_active', 'created_at'],
            ['sku', 'name', 'barcode'],
            ['sku', 'name', 'sale_price', 'created_at'],
            ['is_active', 'category_id'],
            'created_at',
        ));
        $this->register(new DataSource(
            'invoices', Invoice::class, 'invoicing',
            ['id', 'invoice_number', 'date', 'due_date', 'contact_id', 'status', 'payment_status', 'currency', 'total_net', 'total_tax', 'total_gross', 'created_at'],
            ['invoice_number'],
            ['date', 'invoice_number', 'total_gross', 'created_at'],
            ['status', 'payment_status', 'contact_id'],
            'date',
            'date',
        ));
    }

    public function register(DataSource $source): void
    {
        $this->sources[$source->key] = $source;
    }

    public function get(string $key): DataSource
    {
        return $this->sources[$key] ?? throw ScalabilityException::unknownResource($key);
    }

    /**
     * @return array<string, DataSource>
     */
    public function all(): array
    {
        return $this->sources;
    }
}
