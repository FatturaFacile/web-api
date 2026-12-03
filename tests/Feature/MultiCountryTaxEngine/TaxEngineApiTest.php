<?php

declare(strict_types=1);

use App\Models\User;
use Database\Seeders\MultiCountryTaxEngineSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->seed(MultiCountryTaxEngineSeeder::class);
});

it('resolves tax regime and submits ViDA DRR via API', function (): void {
    $user = User::factory()->create();

    $resolveResponse = $this->actingAs($user)
        ->postJson('/api/v1/tax-engine/resolve', [
            'seller_country' => 'IT',
            'buyer_country' => 'DE',
            'buyer_type' => 'B2B',
            'product_category' => 'GOODS',
            'supply_date' => '2026-06-15',
            'net_amount' => 1500.00,
            'buyer_vat_number' => 'DE123456789',
        ]);

    $resolveResponse->assertOk()
        ->assertJsonPath('success', true)
        ->assertJsonPath('data.regime', 'INTRA_EU_B2B_RC');

    $vidaResponse = $this->actingAs($user)
        ->postJson('/api/v1/tax-engine/vida-drr', [
            'invoice_number' => 'INV-VIDA-001',
            'seller_country' => 'IT',
            'buyer_country' => 'DE',
            'buyer_type' => 'B2B',
            'product_category' => 'GOODS',
            'supply_date' => '2026-06-15',
            'net_amount' => 1500.00,
            'buyer_vat_number' => 'DE123456789',
        ]);

    $vidaResponse->assertCreated()
        ->assertJsonPath('success', true)
        ->assertJsonPath('data.status', 'SUBMITTED');
});
