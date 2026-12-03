<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\PluginMarketplace\Application\Services\PluginHookDispatcher;
use Modules\PluginMarketplace\Domain\Enums\PluginHook;
use Modules\PluginMarketplace\Models\PluginExecutionAudit;

require_once __DIR__.'/PluginSupport.php';

uses(RefreshDatabase::class);

/**
 * Writes audit rows of the company through the sandbox: `$outcomes` is a list of true (success) and false (failure), one hook execution each.
 *
 * @param  list<bool>  $outcomes
 */
function plgRunHooks(array $outcomes): void
{
    config(['plugins.circuit_breaker.failure_threshold' => 100]);
    $next = null;
    plgBind(PLG_TEST_PLUGIN_ID, 'invoice-hook', plgHook(function () use (&$next): void {
        if ($next === false) {
            throw new RuntimeException("failure at {$next}\nline two of the stack");
        }
    }));

    foreach ($outcomes as $outcome) {
        $next = $outcome;
        app(PluginHookDispatcher::class)->dispatch(PluginHook::InvoiceIssued, []);
        test()->travel(1)->hours();
    }
}

test('the execution log is paginated, newest first, with duration and error', function (): void {
    plgSetUp($this);
    plgPublish();
    plgInstalled($this);
    plgRunHooks([true, false, true, true, false]);

    $page = $this->getJson(PLG_API.'/executions?per_page=2')->assertOk()->assertJsonPath('meta.total', 5)->assertJsonPath('meta.last_page', 3)->assertJsonPath('meta.per_page', 2)->json('data');

    expect($page)->toHaveCount(2)
        ->and($page[0]['success'])->toBeFalse()->and($page[0]['error_log'])->toContain('line two of the stack')
        ->and($page[0]['hook_event_name'])->toBe('invoice.issued')->and($page[0]['plugin_id'])->toBe(PLG_TEST_PLUGIN_ID)
        ->and($page[0]['duration_ms'])->toBeInt()->and($page[0]['executed_at'])->toBeString()
        ->and($page[1]['success'])->toBeTrue()->and($page[1]['error_log'])->toBeNull()
        ->and(strtotime($page[0]['executed_at']))->toBeGreaterThan(strtotime($page[1]['executed_at']));

    $this->getJson(PLG_API.'/executions?per_page=2&page=3')->assertOk()->assertJsonCount(1, 'data');
});

test('the execution log filters by outcome, plugin and date range', function (): void {
    plgSetUp($this);
    plgPublish();
    plgInstalled($this);
    plgRunHooks([true, false, true, false]);

    $this->getJson(PLG_API.'/executions?success=false')->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson(PLG_API.'/executions?success=true')->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson(PLG_API.'/executions?plugin_id='.PLG_TEST_PLUGIN_ID)->assertOk()->assertJsonPath('meta.total', 4);
    $this->getJson(PLG_API.'/executions?plugin_id=ch.other.plugin-x')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(PLG_API.'/executions?from='.urlencode('2027-03-01 10:30:00'))->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson(PLG_API.'/executions?to='.urlencode('2027-03-01 10:30:00'))->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson(PLG_API.'/executions?from='.urlencode('2027-03-01 09:30:00').'&to='.urlencode('2027-03-01 10:30:00').'&success=false')->assertOk()->assertJsonPath('meta.total', 1);

    expect(PluginExecutionAudit::query()->count())->toBe(4);
});

test('an installed plugin carries its failure count and health into the monitor', function (): void {
    plgSetUp($this);
    plgPublish();
    plgInstalled($this);
    plgRunHooks([false, false]);

    $this->getJson(PLG_API.'/installed')->assertOk()->assertJsonPath('data.0.consecutive_failures', 2)->assertJsonPath('data.0.health', 'healthy');
});
