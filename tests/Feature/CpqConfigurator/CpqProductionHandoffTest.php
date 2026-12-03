<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\CpqConfigurator\Models\CpqConfiguredInstance;
use Modules\Manufacturing\Models\MfgBom;
use Modules\Manufacturing\Models\MfgOperation;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\Manufacturing\Models\MfgRouting;
use Modules\Manufacturing\Models\MfgWorkCenter;

require_once __DIR__.'/CpqConfiguratorSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    cpqSetUp($this);
});

function cpqConfirmedInstance(object $test): string
{
    return $test->postJson(cpqUrl('/models/'.cpqModel($test)->id.'/confirm'), ['selections' => cpqPumpSelections(), 'quantity' => 2])->assertCreated()->json('data.id');
}

function cpqCreateWorkCenters(object $test): void
{
    foreach (['WC-ASM', 'WC-WLD', 'WC-ELE', 'WC-TST'] as $code) {
        MfgWorkCenter::factory()->create(['tenant_id' => $test->tenant->id, 'work_center_code' => $code]);
    }
}

it('refuses the hand-off while the work centres of the routing do not exist', function (): void {
    $id = cpqConfirmedInstance($this);

    $this->postJson(cpqUrl("/instances/{$id}/production-orders"), ['quantity' => 2])
        ->assertUnprocessable()
        ->assertJsonValidationErrors(['routing', 'work_centers'])
        ->assertJsonPath('errors.routing.0', 'CPQ_CONFIGURATOR.ERR.WORK_CENTER_MISSING');

    expect(MfgProductionOrder::query()->count())->toBe(0)
        ->and(CpqConfiguredInstance::query()->findOrFail($id)->mfg_routing_id)->toBeNull();
});

it('releases the BOM, materialises the routing and plans a production order from a configured instance', function (): void {
    cpqCreateWorkCenters($this);
    $id = cpqConfirmedInstance($this);

    $response = $this->postJson(cpqUrl("/instances/{$id}/production-orders"), ['quantity' => 2, 'planned_start_date' => '2027-07-01', 'notes' => 'Urgent'])->assertCreated();

    $instance = CpqConfiguredInstance::query()->findOrFail($id);
    $order = MfgProductionOrder::query()->findOrFail($response->json('data.production_order_id'));

    expect($instance->mfg_routing_id)->not->toBeNull()
        ->and(MfgBom::query()->findOrFail($instance->mfg_bom_id)->isDraft())->toBeFalse()
        ->and((string) $order->mfg_item_id)->toBe((string) $instance->mfg_item_id)
        ->and((string) $order->bom_id)->toBe((string) $instance->mfg_bom_id)
        ->and((string) $order->routing_id)->toBe((string) $instance->mfg_routing_id)
        ->and(MfgOperation::query()->where('routing_id', $instance->mfg_routing_id)->count())->toBe(count($instance->snapshot['routing']))
        ->and($response->json('data.order_number'))->toBe($order->order_number)
        ->and($response->json('data.planned_start_date'))->toBe('2027-07-01');
});

it('reuses the routing and the released BOM on the next hand-off and lists both orders', function (): void {
    cpqCreateWorkCenters($this);
    $id = cpqConfirmedInstance($this);

    $this->postJson(cpqUrl("/instances/{$id}/production-orders"), ['quantity' => 1])->assertCreated();
    $this->postJson(cpqUrl("/instances/{$id}/production-orders"), ['quantity' => 5])->assertCreated();

    expect(MfgRouting::query()->where('mfg_item_id', CpqConfiguredInstance::query()->findOrFail($id)->mfg_item_id)->count())->toBe(1)
        ->and(MfgProductionOrder::query()->count())->toBe(2);

    $this->getJson(cpqUrl("/instances/{$id}/production-orders"))->assertOk()->assertJsonCount(2, 'data');
});

it('validates the quantity and the planned dates', function (): void {
    cpqCreateWorkCenters($this);
    $id = cpqConfirmedInstance($this);

    $this->postJson(cpqUrl("/instances/{$id}/production-orders"), ['quantity' => 0])->assertUnprocessable()->assertJsonValidationErrors('quantity');
    $this->postJson(cpqUrl("/instances/{$id}/production-orders"), ['quantity' => 1, 'planned_start_date' => '2027-07-10', 'planned_end_date' => '2027-07-01'])->assertUnprocessable()->assertJsonValidationErrors('planned_end_date');
    $this->postJson(cpqUrl("/instances/{$id}/production-orders"), ['quantity' => 1, 'sales_order_id' => '0190d3a0-0000-7000-8000-000000000000'])->assertUnprocessable()->assertJsonValidationErrors('sales_order_id');
});

it('reserves the hand-off to managers and production staff', function (string $role, int $status): void {
    cpqCreateWorkCenters($this);
    $id = cpqConfirmedInstance($this);

    cpqActor($this, $role);
    $this->postJson(cpqUrl("/instances/{$id}/production-orders"), ['quantity' => 1])->assertStatus($status);
})->with([
    'sales manager' => ['sales_manager', 201],
    'production' => ['production', 201],
    'sales' => ['sales', 403],
    'plain member' => ['member', 403],
]);

it('keeps the hand-offs inside the company', function (): void {
    cpqCreateWorkCenters($this);
    $id = cpqConfirmedInstance($this);

    $other = cpqTenant('Altra Srl');
    cpqActor($this, 'owner', $other);

    $this->postJson(cpqUrl("/instances/{$id}/production-orders"), ['quantity' => 1])->assertNotFound();
    $this->getJson(cpqUrl("/instances/{$id}/production-orders"))->assertNotFound();
});
