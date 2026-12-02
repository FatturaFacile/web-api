<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\LazilyRefreshDatabase;
use Modules\ScrapMetalTrading\Models\WeighbridgeTicket;

require_once __DIR__.'/Logistics/fixtures.php';

uses(LazilyRefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    logisticsUser($this->tenant);
});

it('creates a two-pass weighbridge ticket and records second weigh with tare registry', function (): void {
    $createResponse = $this->postJson('/api/v1/scrap-metal/tickets', [
        'direction' => 'INBOUND',
        'license_plate' => 'AB 123 CD',
        'gross_kg' => 24500,
        'weigh_mode' => 'TWO_PASS',
        'currency' => 'EUR',
    ]);

    $createResponse->assertCreated();
    $ticketId = $createResponse->json('data.id');

    $tareResponse = $this->postJson("/api/v1/scrap-metal/tickets/{$ticketId}/tare", [
        'tare_kg' => 9500,
        'save_to_registry' => true,
    ]);

    $tareResponse->assertOk()
        ->assertJsonPath('data.net_kg', 15000)
        ->assertJsonPath('data.status', 'COMPLETED');
});

it('rejects private seller cash purchase receipt above AML threshold', function (): void {
    $ticket = WeighbridgeTicket::query()->create([
        'tenant_id' => $this->tenant->id,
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

    $response = $this->postJson('/api/v1/scrap-metal/purchase-receipts', [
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
