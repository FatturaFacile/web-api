<?php

declare(strict_types=1);

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Scheduling\Schedule;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Str;
use Modules\DynamicMultiCurrencyPricing\Application\Services\FxCorridorMonitorService;
use Modules\DynamicMultiCurrencyPricing\Jobs\EvaluateFxCorridorsJob;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorBreachProposal;
use Modules\DynamicMultiCurrencyPricing\Notifications\FxCorridorBreachNotification;

require_once __DIR__.'/FxPricingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    fxpSetUp($this);
    $this->list = fxpList($this);
    $this->rule = fxpCorridor($this->list);
    $this->monitor = app(FxCorridorMonitorService::class);
});

/**
 * One daily evaluation on a day with the given SNB rate (1 EUR in CHF).
 *
 * @return array<string, mixed>
 */
function fxpEvaluateDay(object $test, string $date, ?string $rate): array
{
    if ($rate !== null) {
        fxpRate('EUR', 'CHF', $rate, $date);
    }

    return $test->monitor->evaluate($test->rule->refresh(), fxpDay($date));
}

it('keeps a spot rate inside the corridor at zero days', function (): void {
    $result = fxpEvaluateDay($this, '2027-03-01', '0.9600');

    expect($result['outcome'])->toBe('EVALUATED')
        ->and($result['breach_streak_days'])->toBe(0)
        ->and($result['lower_bound'])->toBe('0.926250')
        ->and($result['upper_bound'])->toBe('0.973750')
        ->and($result['spot_rate'])->toBe('0.960000')
        ->and($result['proposal_id'])->toBeNull()
        ->and(FxCorridorBreachProposal::query()->count())->toBe(0);
});

it('counts each consecutive day outside the corridor and raises one proposal at the threshold', function (): void {
    Notification::fake();
    $manager = fxpUser($this, 'sales_manager');

    expect(fxpEvaluateDay($this, '2027-03-01', '0.9800')['breach_streak_days'])->toBe(1)
        ->and(fxpEvaluateDay($this, '2027-03-02', '0.9810')['breach_streak_days'])->toBe(2)
        ->and(FxCorridorBreachProposal::query()->count())->toBe(0);

    $third = fxpEvaluateDay($this, '2027-03-03', '0.9820');

    expect($third['breach_streak_days'])->toBe(3)->and($third['breach_direction'])->toBe('ABOVE_UPPER')->and($third['proposal_id'])->not->toBeNull();

    $proposal = FxCorridorBreachProposal::query()->sole();
    expect($proposal->status->value)->toBe('PENDING')
        ->and($proposal->breach_days)->toBe(3)
        ->and($proposal->detected_spot_rate)->toBe('0.982000')
        ->and($proposal->proposed_new_fx_rate)->toBe('0.982000')
        ->and($proposal->reference_rate)->toBe('0.950000')
        ->and($proposal->deviation_pct)->toBe('3.3684')
        ->and($proposal->currency_price_list_id)->toBe($this->list->id);

    Notification::assertSentTo($manager, FxCorridorBreachNotification::class, fn (FxCorridorBreachNotification $notification): bool => $notification->proposalId === (string) $proposal->id && $notification->replace['days'] === '3');
});

it('refreshes the pending proposal while the breach goes on and notifies only once', function (): void {
    Notification::fake();
    $director = fxpUser($this, 'owner');

    foreach (['2027-03-01' => '0.9800', '2027-03-02' => '0.9810', '2027-03-03' => '0.9820', '2027-03-04' => '0.9850'] as $date => $rate) {
        fxpEvaluateDay($this, $date, $rate);
    }

    $proposal = FxCorridorBreachProposal::query()->sole();

    expect($proposal->breach_days)->toBe(4)->and($proposal->detected_spot_rate)->toBe('0.985000');
    Notification::assertSentToTimes($director, FxCorridorBreachNotification::class, 1);
});

it('resets the streak when the rate is back inside the corridor and dismisses the obsolete proposal', function (): void {
    Notification::fake();

    foreach (['2027-03-01' => '0.9800', '2027-03-02' => '0.9810', '2027-03-03' => '0.9820'] as $date => $rate) {
        fxpEvaluateDay($this, $date, $rate);
    }

    $recovered = fxpEvaluateDay($this, '2027-03-04', '0.9550');

    expect($recovered['breach_streak_days'])->toBe(0)->and($recovered['breach_direction'])->toBeNull()
        ->and(FxCorridorBreachProposal::query()->sole()->status->value)->toBe('DISMISSED');

    // The next breach starts counting from one again.
    expect(fxpEvaluateDay($this, '2027-03-05', '0.9000')['breach_streak_days'])->toBe(1);
});

it('detects a breach below the lower bound', function (): void {
    $result = fxpEvaluateDay($this, '2027-03-01', '0.9200');

    expect($result['breach_streak_days'])->toBe(1)->and($result['breach_direction'])->toBe('BELOW_LOWER')->and($result['deviation_pct'])->toBe('-3.1579');
});

it('counts a rate date once however many times the corridor is evaluated that day', function (): void {
    fxpRate('EUR', 'CHF', '0.9800', '2027-03-01');

    $first = $this->monitor->evaluate($this->rule->refresh(), fxpDay('2027-03-01'));
    $second = $this->monitor->evaluate($this->rule->refresh(), fxpDay('2027-03-01'));
    $third = $this->monitor->evaluate($this->rule->refresh(), fxpDay('2027-03-01'));

    expect($first['outcome'])->toBe('EVALUATED')
        ->and($second['outcome'])->toBe('ALREADY_EVALUATED')
        ->and($third['breach_streak_days'])->toBe(1);
});

it('skips a day without a recent rate instead of counting it', function (): void {
    fxpEvaluateDay($this, '2027-03-01', '0.9800');

    $nothing = $this->monitor->evaluate($this->rule->refresh(), fxpDay('2027-03-20'));

    expect($nothing['outcome'])->toBe('NO_RATE')->and($nothing['breach_streak_days'])->toBe(1)->and($nothing['spot_rate'])->toBeNull();
});

it('evaluates a list against the rate of its own FX source only', function (): void {
    $ecbList = fxpList($this, ['code' => 'EUR-CHF-ECB', 'fx_source' => 'ECB_BCE']);
    $ecbRule = fxpCorridor($ecbList);
    fxpRate('EUR', 'CHF', '0.9800', '2027-03-01', 'snb');

    expect($this->monitor->evaluate($ecbRule, fxpDay('2027-03-01'))['outcome'])->toBe('NO_RATE');

    fxpRate('EUR', 'CHF', '0.9600', '2027-03-01', 'ecb');

    expect($this->monitor->evaluate($ecbRule->refresh(), fxpDay('2027-03-01')))->toMatchArray(['outcome' => 'EVALUATED', 'spot_rate' => '0.960000', 'breach_streak_days' => 0]);
});

it('does not raise a proposal when the automatic proposal is off, and ignores inactive corridors', function (): void {
    $this->rule->update(['auto_propose_recalculation' => false]);

    foreach (['2027-03-01', '2027-03-02', '2027-03-03'] as $date) {
        fxpEvaluateDay($this, $date, '0.9800');
    }

    expect(FxCorridorBreachProposal::query()->count())->toBe(0)->and($this->rule->refresh()->current_breach_streak_days)->toBe(3);

    $this->rule->update(['is_active' => false]);
    expect($this->monitor->evaluate($this->rule->refresh(), fxpDay('2027-03-04'))['outcome'])->toBe('INACTIVE');
});

it('evaluates every active corridor of the company', function (): void {
    fxpList($this, ['code' => 'EUR-CHF-2']);
    fxpRate('EUR', 'CHF', '0.9800', '2027-03-01');

    $results = $this->monitor->evaluateAll(fxpDay('2027-03-01'));

    expect($results)->toHaveCount(2)->and(array_column($results, 'outcome'))->each->toBe('EVALUATED');
});

it('evaluates the corridors of every company in the scheduled job, one company after the other', function (): void {
    fxpRate('EUR', 'CHF', '0.9800', '2027-03-01');

    (new EvaluateFxCorridorsJob((string) $this->tenant->id))->handle($this->monitor, app(TenantContext::class));

    expect($this->rule->refresh()->current_breach_streak_days)->toBe(1)->and($this->rule->last_spot_rate)->toBe('0.980000');
});

it('runs the corridor evaluation from the console for one company', function (): void {
    fxpRate('EUR', 'CHF', '0.9800', '2027-03-01');

    $this->artisan('fx-pricing:evaluate-corridors', ['--tenant' => (string) $this->tenant->id])->expectsOutput('1 corridor(s) evaluated.')->assertSuccessful();

    expect($this->rule->refresh()->current_breach_streak_days)->toBe(1);
});

it('schedules the daily corridor evaluation after the rate ingestion', function (): void {
    $events = collect(app(Schedule::class)->events())->filter(fn ($event): bool => str_contains((string) $event->description, 'EvaluateFxCorridorsJob'));

    expect($events)->toHaveCount(1)->and($events->first()->expression)->toBe('0 17 * * *');
});

it('lists the proposals and lets a manager dismiss one', function (): void {
    foreach (['2027-03-01', '2027-03-02', '2027-03-03'] as $date) {
        fxpEvaluateDay($this, $date, '0.9800');
    }

    $id = (string) $this->getJson(FXP_API.'/corridor-proposals?status=PENDING')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.price_list.code', 'EUR-CHF')->json('data.0.id');

    $this->postJson(FXP_API.'/corridor-proposals/'.$id.'/dismiss')->assertOk()->assertJsonPath('data.status', 'DISMISSED')->assertJsonPath('data.reviewed_by_user_id', (string) $this->actor->id);
    $this->postJson(FXP_API.'/corridor-proposals/'.$id.'/dismiss')->assertUnprocessable()->assertJsonPath('code', 'proposal_not_pending');
    $this->getJson(FXP_API.'/corridor-proposals?status=PENDING')->assertOk()->assertJsonPath('meta.total', 0);
});

it('evaluates a corridor on demand through the API', function (): void {
    fxpRate('EUR', 'CHF', '0.9800', '2027-03-01');

    $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/corridor/evaluate')->assertOk()
        ->assertJsonPath('data.outcome', 'EVALUATED')->assertJsonPath('data.breach_streak_days', 1)->assertJsonPath('data.spot_rate', '0.980000');
});

it('notifies only the commercial managers and directors of the company', function (): void {
    Notification::fake();
    $bystander = fxpUser($this, 'member');
    $otherCompany = User::create(['name' => 'Elsewhere', 'email' => 'else@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $otherCompany->tenants()->attach($this->otherTenant->id, ['id' => (string) Str::uuid(), 'role' => 'owner', 'permissions' => json_encode([])]);

    foreach (['2027-03-01', '2027-03-02', '2027-03-03'] as $date) {
        fxpEvaluateDay($this, $date, '0.9800');
    }

    Notification::assertNotSentTo($bystander, FxCorridorBreachNotification::class);
    Notification::assertNotSentTo($otherCompany, FxCorridorBreachNotification::class);
});
