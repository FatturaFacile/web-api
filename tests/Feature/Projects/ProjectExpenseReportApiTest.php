<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\Projects\Models\ProjectCostEntry;
use Modules\Projects\Models\ProjectExpenseItem;
use Modules\Projects\Models\ProjectExpenseReport;

require_once __DIR__.'/ProjectsSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => projectsSetUp($this));
afterEach(fn () => app(TenantContext::class)->clear());

/**
 * A report in the accounting currency of the test company, with a meal and a mileage line.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function expensePayload(string $projectId, array $overrides = []): array
{
    return [
        'title' => 'Client visit',
        'period_start' => now()->subDays(5)->toDateString(),
        'period_end' => now()->subDay()->toDateString(),
        'currency' => 'EUR',
        'items' => [
            ['expense_date' => now()->subDays(3)->toDateString(), 'project_id' => $projectId, 'category_code' => 'MEALS', 'description' => 'Lunch with the client', 'amount' => 50, 'vat_rate' => 8.1, 'is_billable' => true, 'is_reimbursable' => true],
            ['expense_date' => now()->subDays(2)->toDateString(), 'project_id' => $projectId, 'category_code' => 'MILEAGE', 'description' => 'Drive to the site', 'mileage_km' => 100, 'is_billable' => false, 'is_reimbursable' => true],
        ],
        ...$overrides,
    ];
}

function expenseCreate(object $test, string $projectId, array $overrides = []): TestResponse
{
    return $test->postJson('/api/v1/projects/expenses/reports', expensePayload($projectId, $overrides));
}

test('an expense report prices mileage, extracts the VAT and totals the lines in the report currency', function (): void {
    $project = projectsProject($this);
    projectsActAs($this, $this->member);

    $response = expenseCreate($this, $project->id)->assertCreated();

    $response->assertJsonPath('data.status', 'Draft')->assertJsonPath('data.employee_id', $this->member->id)
        ->assertJsonPath('data.total_amount', '95.00')->assertJsonPath('data.billable_amount', '50.00')->assertJsonPath('data.reimbursable_amount', '95.00')
        ->assertJsonCount(2, 'data.items');
    $items = collect($response->json('data.items'))->keyBy('category_code');

    expect($items['MILEAGE'])->toMatchArray(['amount' => '45.00', 'mileage_km' => '100.00', 'mileage_rate' => '0.4500'])
        ->and($items['MEALS']['vat_amount'])->toBe('3.75')->and($items['MEALS']['billing_status'])->toBe('Unbilled');
});

test('editing the report replaces its lines and keeps the receipts of the lines that stay', function (): void {
    Storage::fake('local');
    $project = projectsProject($this);
    projectsActAs($this, $this->member);
    $created = expenseCreate($this, $project->id)->assertCreated();
    $reportId = $created->json('data.id');
    $meal = collect($created->json('data.items'))->firstWhere('category_code', 'MEALS');

    $this->postJson("/api/v1/projects/expenses/reports/{$reportId}/items/{$meal['id']}/receipt", ['receipt' => UploadedFile::fake()->create('lunch.pdf', 100, 'application/pdf')])
        ->assertOk()->assertJsonPath('data.receipt_name', 'lunch.pdf');
    expect(Storage::disk('local')->allFiles())->toHaveCount(1);

    $payload = expensePayload($project->id);
    $payload['items'] = [[...$payload['items'][0], 'id' => $meal['id'], 'amount' => 60]];
    $this->putJson("/api/v1/projects/expenses/reports/{$reportId}", $payload)->assertOk()
        ->assertJsonCount(1, 'data.items')->assertJsonPath('data.total_amount', '60.00')->assertJsonPath('data.items.0.receipt_name', 'lunch.pdf');
    expect(ProjectExpenseItem::query()->count())->toBe(1);

    $this->getJson("/api/v1/projects/expenses/reports/{$reportId}/items/{$meal['id']}/receipt")->assertOk();

    $this->putJson("/api/v1/projects/expenses/reports/{$reportId}", [...$payload, 'items' => []])->assertOk();
    expect(Storage::disk('local')->allFiles())->toHaveCount(0);
});

test('invalid lines are refused', function (): void {
    $project = projectsProject($this);
    projectsActAs($this, $this->member);

    $mileage = expensePayload($project->id)['items'][1];
    expenseCreate($this, $project->id, ['items' => [[...$mileage, 'mileage_km' => null]]])->assertUnprocessable();
    expenseCreate($this, $project->id, ['items' => [[...$mileage, 'category_code' => 'YACHT']]])->assertUnprocessable();
    expenseCreate($this, $project->id, ['currency' => 'USD'])->assertUnprocessable();
    expenseCreate($this, $project->id, ['period_end' => now()->subDays(30)->toDateString()])->assertUnprocessable();
    expenseCreate($this, (string) Str::uuid())->assertUnprocessable();
    expect(ProjectExpenseReport::query()->count())->toBe(0);
});

test('a receipt must be an image or a PDF', function (): void {
    Storage::fake('local');
    $project = projectsProject($this);
    projectsActAs($this, $this->member);
    $created = expenseCreate($this, $project->id)->assertCreated();
    $itemId = $created->json('data.items.0.id');

    $this->postJson("/api/v1/projects/expenses/reports/{$created->json('data.id')}/items/{$itemId}/receipt", ['receipt' => UploadedFile::fake()->create('virus.exe', 10)])->assertUnprocessable();
});

test('submission needs lines, then approval books the cost, queues the billable lines and releases the reimbursement', function (): void {
    $project = projectsProject($this);
    projectsActAs($this, $this->member);
    $empty = expenseCreate($this, $project->id, ['items' => []])->assertCreated();
    $this->postJson("/api/v1/projects/expenses/reports/{$empty->json('data.id')}/submit")->assertUnprocessable();

    $reportId = expenseCreate($this, $project->id)->assertCreated()->json('data.id');
    $this->postJson("/api/v1/projects/expenses/reports/{$reportId}/submit")->assertOk()->assertJsonPath('data.status', 'Submitted');
    $this->putJson("/api/v1/projects/expenses/reports/{$reportId}", expensePayload($project->id))->assertForbidden();
    $this->postJson("/api/v1/projects/expenses/reports/{$reportId}/approve")->assertForbidden();

    projectsActAs($this, $this->owner);
    $this->getJson('/api/v1/projects/timesheets/approvals/inbox?scope=line_manager')->assertOk()->assertJsonPath('data.line_manager.expense_reports.0.id', $reportId);
    $this->postJson("/api/v1/projects/expenses/reports/{$reportId}/approve")->assertOk()->assertJsonPath('data.status', 'Approved');

    expect(ProjectCostEntry::query()->where('project_id', $project->id)->where('cost_category', 'expense')->count())->toBe(2)
        ->and((float) ProjectCostEntry::query()->where('project_id', $project->id)->sum('total_cost'))->toBe(95.0)
        ->and(ProjectExpenseItem::query()->where('billing_status', 'ReadyToBill')->count())->toBe(1)
        ->and(ProjectExpenseItem::query()->where('billing_status', 'Unbilled')->count())->toBe(1);

    $this->getJson('/api/v1/projects/timesheets/unbilled?project_id='.$project->id)->assertOk()
        ->assertJsonPath('data.totals.expenses', '50.00')->assertJsonPath('data.groups.0.entries.0.type', 'expense');

    $this->postJson("/api/v1/projects/expenses/reports/{$reportId}/approve")->assertStatus(409);
    $this->postJson("/api/v1/projects/expenses/reports/{$reportId}/mark-paid")->assertOk()->assertJsonPath('data.status', 'Paid');
    $this->postJson("/api/v1/projects/expenses/reports/{$reportId}/mark-paid")->assertStatus(409);
});

test('a rejected report goes back to the author with the reason and can be corrected and resubmitted', function (): void {
    $project = projectsProject($this);
    projectsActAs($this, $this->member);
    $reportId = expenseCreate($this, $project->id)->assertCreated()->json('data.id');
    $this->postJson("/api/v1/projects/expenses/reports/{$reportId}/submit")->assertOk();

    projectsActAs($this, $this->owner);
    $this->postJson("/api/v1/projects/expenses/reports/{$reportId}/reject", ['reason' => ''])->assertUnprocessable();
    $this->postJson("/api/v1/projects/expenses/reports/{$reportId}/reject", ['reason' => 'Receipt missing'])->assertOk()
        ->assertJsonPath('data.status', 'Rejected')->assertJsonPath('data.rejection_reason', 'Receipt missing');
    expect(ProjectCostEntry::query()->count())->toBe(0);

    projectsActAs($this, $this->member);
    $this->putJson("/api/v1/projects/expenses/reports/{$reportId}", expensePayload($project->id, ['title' => 'Client visit (fixed)']))->assertOk()->assertJsonPath('data.title', 'Client visit (fixed)');
    $this->postJson("/api/v1/projects/expenses/reports/{$reportId}/submit")->assertOk()->assertJsonPath('data.status', 'Submitted')->assertJsonPath('data.rejection_reason', null);
});

test('only the owner of a draft deletes it, and a member lists only their reports', function (): void {
    $project = projectsProject($this);
    projectsActAs($this, $this->member);
    $mine = expenseCreate($this, $project->id)->assertCreated()->json('data.id');
    projectsActAs($this, $this->manager);
    $theirs = expenseCreate($this, $project->id)->assertCreated()->json('data.id');

    projectsActAs($this, $this->member);
    $this->getJson('/api/v1/projects/expenses/reports')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $mine);
    $this->getJson("/api/v1/projects/expenses/reports/{$theirs}")->assertForbidden();
    $this->deleteJson("/api/v1/projects/expenses/reports/{$theirs}")->assertForbidden();

    projectsActAs($this, $this->owner);
    $this->getJson('/api/v1/projects/expenses/reports')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson('/api/v1/projects/expenses/reports?status=Submitted')->assertOk()->assertJsonCount(0, 'data');

    projectsActAs($this, $this->member);
    $this->deleteJson("/api/v1/projects/expenses/reports/{$mine}")->assertOk();
    expect(ProjectExpenseReport::query()->count())->toBe(1);
});

test('a report in a currency without a published rate cannot be approved', function (): void {
    $project = projectsProject($this);
    projectsActAs($this, $this->member);
    $reportId = expenseCreate($this, $project->id, ['currency' => 'CHF'])->assertCreated()->json('data.id');
    $this->postJson("/api/v1/projects/expenses/reports/{$reportId}/submit")->assertOk();

    projectsActAs($this, $this->owner);
    $this->postJson("/api/v1/projects/expenses/reports/{$reportId}/approve")->assertUnprocessable()->assertJsonValidationErrors(['currency']);
    expect(ProjectCostEntry::query()->count())->toBe(0)->and(ProjectExpenseReport::query()->value('status'))->toBe('Submitted');
});

test('reports of another company are invisible', function (): void {
    $project = projectsProject($this);
    projectsActAs($this, $this->member);
    $reportId = expenseCreate($this, $project->id)->assertCreated()->json('data.id');

    $stranger = projectsUser($this, 'owner', $this->otherTenant);
    projectsActAs($this, $stranger, $this->otherTenant);
    $this->getJson("/api/v1/projects/expenses/reports/{$reportId}")->assertNotFound();
    $this->getJson('/api/v1/projects/expenses/reports')->assertOk()->assertJsonCount(0, 'data');
});
