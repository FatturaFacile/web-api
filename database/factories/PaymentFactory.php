<?php

declare(strict_types=1);

namespace Database\Factories;

use App\Models\Invoice;
use App\Models\Payment;
use App\Models\Tenant;
use Illuminate\Database\Eloquent\Factories\Factory;
use Illuminate\Support\Str;

/**
 * @extends Factory<Payment>
 */
final class PaymentFactory extends Factory
{
    protected $model = Payment::class;

    /**
     * @return array<string, mixed>
     */
    public function definition(): array
    {
        return [
            'id' => (string) Str::uuid7(),
            'tenant_id' => Tenant::factory(),
            // The invoice belongs to the tenant of the payment: it is built once the tenant is known.
            'invoice_id' => static fn (array $attributes): string => (string) Invoice::factory()->create(['tenant_id' => $attributes['tenant_id']])->id,
            'amount' => 100.00,
            'paid_at' => now()->toDateString(),
            'payment_method' => 'bank_transfer',
            'type' => 'payment',
        ];
    }
}
