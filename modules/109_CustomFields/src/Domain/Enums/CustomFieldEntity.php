<?php

declare(strict_types=1);

namespace Modules\CustomFields\Domain\Enums;

use App\Models\Contact;
use App\Models\DeliveryNote;
use App\Models\Invoice;
use App\Models\Product;
use App\Models\Quote;
use Illuminate\Database\Eloquent\Model;

/**
 * Entities that carry custom fields (and that can be the target of an entity reference field).
 */
enum CustomFieldEntity: string
{
    case Customer = 'customer';
    case Product = 'product';
    case Quote = 'quote';
    case Invoice = 'invoice';
    case DeliveryNote = 'delivery_note';

    /**
     * @return class-string<Model>
     */
    public function modelClass(): string
    {
        return match ($this) {
            self::Customer => Contact::class,
            self::Product => Product::class,
            self::Quote => Quote::class,
            self::Invoice => Invoice::class,
            self::DeliveryNote => DeliveryNote::class,
        };
    }

    public function table(): string
    {
        return match ($this) {
            self::Customer => 'contacts',
            self::Product => 'products',
            self::Quote => 'quotes',
            self::Invoice => 'invoices',
            self::DeliveryNote => 'delivery_notes',
        };
    }

    /**
     * Columns of the entity that formulas and visibility rules can read next to the custom fields.
     *
     * @return list<string>
     */
    public function standardFields(): array
    {
        return match ($this) {
            self::Customer => ['type', 'legal_type', 'country', 'company_name', 'first_name', 'last_name', 'email', 'payment_terms_days', 'document_language'],
            self::Product => ['sku', 'name', 'unit_measure', 'cost_price', 'sale_price', 'tax_rate'],
            self::Quote => ['quote_number', 'date', 'valid_until', 'currency', 'total_net', 'total_tax', 'total_gross', 'status'],
            self::Invoice => ['invoice_number', 'invoice_type', 'date', 'due_date', 'currency', 'total_net', 'total_tax', 'total_gross', 'payment_status'],
            self::DeliveryNote => ['ddt_number', 'date', 'currency', 'packages_count', 'gross_weight_kg'],
        };
    }

    /**
     * Column holding the human readable label of a record, used to resolve entity reference fields.
     *
     * @return list<string>
     */
    public function labelColumns(): array
    {
        return match ($this) {
            self::Customer => ['company_name', 'first_name', 'last_name'],
            self::Product => ['sku', 'name'],
            self::Quote => ['quote_number'],
            self::Invoice => ['invoice_number'],
            self::DeliveryNote => ['ddt_number'],
        };
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
