<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/AttendanceSupport.php';

uses(RefreshDatabase::class);

it('lists what the personnel office has to decide for a month', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('CH', true);
    atActAs($this, $tenant, $user);
    atClock($this, '2027-01-18 08:00', 'clock_in')->assertCreated();
    atWorkDay($this, '2027-01-19');
    $this->travelTo(atLocal('2027-01-20 09:00'));
    $this->postJson(AT_API.'/corrections', atCorrection('2027-01-18', 'clock_out', '17:00'))->assertCreated();

    atActAs($this, $tenant, $manager);
    $queue = $this->getJson(AT_API.'/approvals?year=2027&month=1')->assertOk()->assertJsonPath('data.year', 2027)->assertJsonPath('data.month', 1);

    expect($queue->json('data.corrections'))->toHaveCount(1)
        ->and($queue->json('data.corrections.0.request.status'))->toBe('pending')
        ->and($queue->json('data.corrections.0.original_events'))->toHaveCount(1)
        ->and($queue->json('data.corrections.0.original_events.0.event_type'))->toBe('clock_in')
        ->and($queue->json('data.overtime'))->toHaveCount(1)
        ->and($queue->json('data.overtime.0.employee.id'))->toBe($employee)
        ->and($queue->json('data.overtime.0.pending_corrections'))->toBe(1)
        ->and($queue->json('data.overtime.0.can_close'))->toBeFalse()
        ->and($queue->json('data.overtime.0.closed'))->toBeFalse();

    // Another month and another employee filter leave nothing.
    expect($this->getJson(AT_API.'/approvals?year=2027&month=2')->assertOk()->json('data.corrections'))->toBe([])
        ->and($this->getJson(AT_API.'/approvals?year=2027&month=1&employee_id='.fake()->uuid())->assertOk()->json('data.overtime'))->toBe([]);
});

it('says an employee can be closed once nothing is pending', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user] = atCompany('CH', true);
    atActAs($this, $tenant, $user);
    atWorkDay($this, '2027-01-19');

    atActAs($this, $tenant, $manager);
    $row = $this->getJson(AT_API.'/approvals?year=2027&month=1&jurisdiction=CH')->assertOk()->json('data.overtime.0');
    expect($row['can_close'])->toBeTrue()->and($row['worked_minutes'])->toBe(480)->and($row['anomaly_days'])->toBe(0);

    expect($this->getJson(AT_API.'/approvals?year=2027&month=1&jurisdiction=IT')->assertOk()->json('data.overtime'))->toBe([]);
    $this->getJson(AT_API.'/approvals?year=2027&month=13')->assertStatus(422)->assertJsonValidationErrors('month');
});

it('exports the Swiss audit as CSV with the SECO columns and one row per employee and day', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user] = atCompany('CH', true);
    atActAs($this, $tenant, $user);
    atWorkDay($this, '2027-01-19');
    atWorkDay($this, '2027-01-20', '07:00', '17:00', '12:00', '12:30');

    atActAs($this, $tenant, $manager);
    $response = $this->get(AT_API.'/audit-export?jurisdiction=CH&from=2027-01-18&to=2027-01-24&format=csv', ['Accept' => 'text/csv'])->assertOk();

    expect($response->headers->get('Content-Type'))->toContain('text/csv')
        ->and($response->headers->get('Content-Disposition'))->toContain('seco-arg-audit-2027-01-18_2027-01-24.csv')
        ->and($response->headers->get('Cache-Control'))->toContain('no-store');

    $content = $response->getContent();
    expect(str_starts_with($content, "\xEF\xBB\xBF"))->toBeTrue();
    $lines = array_values(array_filter(preg_split('/\r?\n/', substr($content, 3)) ?: []));
    expect($lines)->toHaveCount(3)
        ->and($lines[1])->toContain('2027-01-19')->toContain('08:00>12:00 | 13:00>17:00')
        ->and($lines[2])->toContain('2027-01-20');
});

it('exports the Italian audit with the LUL columns and the filters of the employee', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('IT', true);
    atActAs($this, $tenant, $user);
    atWorkDay($this, '2027-01-19');

    atActAs($this, $tenant, $manager);
    $json = $this->getJson(AT_API.'/audit-export?jurisdiction=IT&from=2027-01-01&to=2027-01-31&format=json&employee_id='.$employee)->assertOk();

    expect($json->headers->get('Content-Disposition'))->toContain('lul-audit-2027-01-01_2027-01-31.json');
    $report = json_decode($json->getContent(), true);
    expect($report['report'])->toBe('lul_dlgs66')
        ->and($report['columns'])->toContain('ordinary_minutes')->toContain('meal_voucher')->not->toContain('ueberstunden_minutes')
        ->and($report['rows'])->toHaveCount(1)
        ->and($report['rows'][0]['date'])->toBe('2027-01-19')
        ->and($report['rows'][0]['ordinary_minutes'])->toBe(480);

    $none = json_decode($this->getJson(AT_API.'/audit-export?jurisdiction=IT&from=2027-01-01&to=2027-01-31&format=json&employee_id='.fake()->uuid())->assertOk()->getContent(), true);
    expect($none['rows'])->toBe([]);
});

it('renders the audit as a PDF and counts the manual corrections', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('CH', true);
    atActAs($this, $tenant, $user);
    atClock($this, '2027-01-18 08:00', 'clock_in')->assertCreated();
    $this->travelTo(atLocal('2027-01-19 09:00'));
    $id = (string) $this->postJson(AT_API.'/corrections', atCorrection('2027-01-18', 'clock_out', '17:00'))->assertCreated()->json('data.id');
    atActAs($this, $tenant, $manager);
    $this->postJson(AT_API."/corrections/{$id}/approve")->assertOk();

    $report = json_decode($this->getJson(AT_API.'/audit-export?jurisdiction=CH&from=2027-01-18&to=2027-01-18&format=json')->assertOk()->getContent(), true);
    expect($report['rows'])->toHaveCount(1)->and($report['rows'][0]['manual_corrections'])->toBe(1)->and($report['rows'][0]['employee_name'])->toBe('Anna Rossi');

    $pdf = $this->get(AT_API.'/audit-export?jurisdiction=CH&from=2027-01-18&to=2027-01-18&format=pdf')->assertOk();
    expect($pdf->headers->get('Content-Type'))->toContain('application/pdf')->and(str_starts_with($pdf->getContent(), '%PDF'))->toBeTrue();
    expect($employee)->not->toBeEmpty();
});

it('validates the audit export parameters', function (): void {
    ['tenant' => $tenant, 'manager' => $manager] = atCompany('CH');
    atActAs($this, $tenant, $manager);

    $this->getJson(AT_API.'/audit-export')->assertStatus(422)->assertJsonValidationErrors(['jurisdiction', 'from', 'to']);
    $this->getJson(AT_API.'/audit-export?jurisdiction=CH&from=2027-02-01&to=2027-01-01')->assertStatus(422)->assertJsonValidationErrors('to');
    $this->getJson(AT_API.'/audit-export?jurisdiction=CH&from=2027-01-01&to=2027-01-31&format=xml')->assertStatus(422)->assertJsonValidationErrors('format');
    $this->getJson(AT_API.'/audit-export?jurisdiction=CH&from=2025-01-01&to=2027-01-31')->assertStatus(422)->assertJsonPath('code', 'range_too_long');
});

it('exports only the data of the active company', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user] = atCompany('CH', true);
    atActAs($this, $tenant, $user);
    atWorkDay($this, '2027-01-19');
    ['tenant' => $other, 'manager' => $otherManager] = atCompany('CH', true);

    atActAs($this, $other, $otherManager);
    $report = json_decode($this->getJson(AT_API.'/audit-export?jurisdiction=CH&from=2027-01-01&to=2027-01-31&format=json')->assertOk()->getContent(), true);
    expect($report['rows'])->toBe([]);

    atActAs($this, $tenant, $manager);
    $mine = json_decode($this->getJson(AT_API.'/audit-export?jurisdiction=CH&from=2027-01-01&to=2027-01-31&format=json')->assertOk()->getContent(), true);
    expect($mine['rows'])->toHaveCount(1);
});
