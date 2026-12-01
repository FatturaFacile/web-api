<?php

declare(strict_types=1);

use App\Models\User;
use Illuminate\Foundation\Testing\LazilyRefreshDatabase;
use Modules\ScrapMetalTrading\Models\WeighbridgeTicket;

uses(LazilyRefreshDatabase::class);

it('creates a two-pass weighbridge ticket and records second weigh with tare registry', function (): void {
    $user = User::factory()->create();

    $createResponse = $this->actingAs($user)->postJson('/api/v1/scrap-metal/tickets', [
        'direction' => 'INBOUND',
        'license_plate' => 'AB 123 CD',
        'gross_kg' => 24500,
        'weigh_mode' => 'TWO_PASS',
        'currency' => 'EUR',
    ]);

    $createResponse->assertCreated();
    $ticketId = $createResponse->json('data.id');

    $tareResponse = $this->actingAs($user)->postJson("/api/v1/scrap-metal/tickets/{$ticketId}/tare", [
        'tare_kg' => 9500,
        'save_to_registry' => true,
    ]);

    $tareResponse->assertOk()
        ->assertJsonPath('data.net_kg', 15000)
        ->assertJsonPath('data.status', 'COMPLETED');
});

it('rejects private seller cash purchase receipt above AML threshold', function (): void {
    $user = User::factory()->create();
    $ticket = WeighbridgeTicket::query()->create([
        'tenant_id' => $user->tenant_id ?? '00000000-0000-0000-0000-000000000001',
        'ticket_number' => 'WB-TEST-001',
        'direction' => 'INBOUND',
        'status' => 'COMPLETED',
        'license_plate' => 'TI12345',
        'gross_kg' => 2000,
        'tare_kg' => 1000,
        'net_kg' => 1000,
        'payable_net_kg' => 1000,
        'is_private_seller' => true,
    ]);

    $response = $this->actingAs($user)->postJson('/api/v1/scrap-metal/purchase-receipts', [
        'weighbridge_ticket_id' => $ticket->id,
        'seller_full_name' => 'Mario Rossi',
        'id_document_type' => 'ID_CARD',
        'id_document_number' => 'CA12345AA',
        'waste_origin_declaration' => 'Demolizione privata',
        'payment_method' => 'CASH',
        'currency' => 'EUR',
        'total_amount' => 7500.00,
    ]);

    $response->assertStatus(422);
});
