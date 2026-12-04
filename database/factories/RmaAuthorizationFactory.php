<?php

declare(strict_types=1);

namespace Database\Factories;

use Illuminate\Database\Eloquent\Factories\Factory;
use Illuminate\Support\Str;
use Modules\RmaEngine\Domain\Enums\FiscalCountry;
use Modules\RmaEngine\Domain\Enums\ReturnChannel;
use Modules\RmaEngine\Domain\Enums\RmaStatus;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * @extends Factory<RmaAuthorization>
 */
final class RmaAuthorizationFactory extends Factory
{
    protected $model = RmaAuthorization::class;

    /**
     * @return array<string, mixed>
     */
    public function definition(): array
    {
        return [
            'id' => (string) Str::uuid7(),
            'rma_number' => 'RMA-'.now()->format('Y').'-'.str_pad((string) fake()->unique()->numberBetween(1, 99999), 5, '0', STR_PAD_LEFT),
            'return_channel' => ReturnChannel::B2BCall,
            'status' => RmaStatus::Requested,
            'fiscal_country' => FiscalCountry::IT,
            'currency' => 'EUR',
            'requested_at' => now(),
            'window_overridden' => false,
            'total_refund_amount' => '0.00',
        ];
    }

    public function status(RmaStatus $status): self
    {
        return $this->state(['status' => $status]);
    }

    public function swiss(): self
    {
        return $this->state(['fiscal_country' => FiscalCountry::CH, 'currency' => 'CHF']);
    }
}
