<?php

declare(strict_types=1);

namespace Database\Factories;

use App\Models\Contact;
use App\Models\Invoice;
use App\Models\Tenant;
use Illuminate\Database\Eloquent\Factories\Factory;
use Illuminate\Support\Str;

/**
 * @extends Factory<Invoice>
 */
final class InvoiceFactory extends Factory
{
    protected $model = Invoice::class;

    /**
     * @return array<string, mixed>
     */
    public function definition(): array
    {
        return [
            'id' => (string) Str::uuid7(),
            'tenant_id' => Tenant::factory(),
            'contact_id' => Contact::factory(),
            'invoice_type' => 'standard',
            'status' => 'draft',
            'invoice_number' => 'INV-2027-'.$this->faker->unique()->numerify('######'),
            'date' => now()->toDateString(),
            'due_date' => now()->addDays(30)->toDateString(),
            'currency' => 'EUR',
            'exchange_rate' => 1.0,
            'subtotal' => 1000.00,
            'discount_amount' => 0.00,
            'total_net' => 1000.00,
            'total_tax' => 220.00,
            'total_gross' => 1220.00,
            'receivable_amount' => 1220.00,
            'total_paid' => 0.00,
            'payment_status' => 'unpaid',
            'jurisdiction' => 'IT',
            'split_payment' => false,
            'reverse_charge' => false,
        ];
    }
}
