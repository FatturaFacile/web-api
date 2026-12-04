<?php

declare(strict_types=1);

namespace Database\Factories;

use Illuminate\Database\Eloquent\Factories\Factory;
use Illuminate\Support\Str;
use Modules\RmaEngine\Domain\Enums\ReturnReasonCode;
use Modules\RmaEngine\Models\RmaAuthorizationLine;

/**
 * @extends Factory<RmaAuthorizationLine>
 */
final class RmaAuthorizationLineFactory extends Factory
{
    protected $model = RmaAuthorizationLine::class;

    /**
     * @return array<string, mixed>
     */
    public function definition(): array
    {
        return [
            'id' => (string) Str::uuid7(),
            'requested_qty' => '1.0000',
            'received_qty' => '0.0000',
            'approved_qty' => '0.0000',
            'unit_price' => '100.0000',
            'tax_rate' => '22.00',
            'return_reason_code' => ReturnReasonCode::Defective,
            'restocking_fee_percent' => '0.00',
            'restocking_fee_amount' => '0.00',
            'net_refund_amount' => '0.00',
        ];
    }
}
