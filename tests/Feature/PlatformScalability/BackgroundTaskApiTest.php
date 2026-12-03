<?php

declare(strict_types=1);

use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Queue;
use Illuminate\Support\Facades\Storage;
use Modules\PlatformScalability\Jobs\RunTrackedTaskJob;
use Modules\PlatformScalability\Models\BackgroundTask;
use Modules\PlatformScalability\Services\TaskTracker;
use Modules\PlatformScalability\Support\TaskStatus;

require_once __DIR__.'/ScaleSupport.php';

beforeEach(function (): void {
    psSetUp($this);
});

/**
 * Runs the job of a task the way a worker does.
 */
function psRun(string $taskId): void
{
    app()->call([new RunTrackedTaskJob($taskId), 'handle']);
}

test('starting an export creates a pending task and puts one job on the reports queue', function (): void {
    Queue::fake();

    $response = $this->postJson(PS_API.'/exports', ['resource' => 'contacts', 'format' => 'csv'])->assertStatus(202)
        ->assertJsonPath('data.status', 'pending')->assertJsonPath('data.queue', 'reports')->assertJsonPath('data.type', 'export');

    Queue::assertPushedOn('reports', RunTrackedTaskJob::class, fn (RunTrackedTaskJob $job): bool => $job->taskId === $response->json('data.id'));
    expect($response->json('data'))->not->toHaveKeys(['artifact_path', 'input_path']);
});

test('the same Idempotency-Key returns the task already created and queues nothing more', function (): void {
    Queue::fake();
    $headers = ['Idempotency-Key' => 'export-2027-q1'];

    $first = $this->postJson(PS_API.'/exports', ['resource' => 'contacts', 'format' => 'csv'], $headers)->assertStatus(202);
    $second = $this->postJson(PS_API.'/exports', ['resource' => 'contacts', 'format' => 'csv'], $headers);

    expect($second->json('data.id'))->toBe($first->json('data.id'))
        ->and(BackgroundTask::query()->count())->toBe(1);
    Queue::assertPushed(RunTrackedTaskJob::class, 1);
});

test('an export of a dataset the user cannot read, an unknown dataset and an unknown format are refused', function (): void {
    treasuryActAs($this, treasuryActor($this, 'accountant_readonly'), $this->tenant);

    $this->postJson(PS_API.'/exports', ['resource' => 'nothing', 'format' => 'csv'])->assertStatus(422);
    $this->postJson(PS_API.'/exports', ['resource' => 'contacts', 'format' => 'pdf'])->assertStatus(422);
});

test('the export of a tenant writes only its rows, to a downloadable file on the shared disk', function (): void {
    psContact($this->tenant, ['company_name' => 'Alfa Uno']);
    psContact($this->tenant, ['company_name' => 'Alfa Due']);
    psContact($this->otherTenant, ['company_name' => 'Beta Segreto']);

    $id = (string) $this->postJson(PS_API.'/exports', ['resource' => 'contacts', 'format' => 'csv'])->json('data.id');

    $task = BackgroundTask::query()->findOrFail($id);
    expect($task->status)->toBe(TaskStatus::Completed)->and($task->progress)->toBe(100)->and($task->processed_rows)->toBe(2);

    $csv = $this->get(PS_API.'/tasks/'.$id.'/download')->assertOk()->streamedContent();

    expect($csv)->toContain('Alfa Uno')->toContain('Alfa Due')->not->toContain('Beta Segreto');
    Storage::disk('ps-tasks')->assertExists($task->artifact_path);
});

test('an export in json, ndjson and xml is valid in its format', function (): void {
    psProduct($this->tenant, ['sku' => 'P-1', 'name' => 'Vite & dado']);

    foreach (['json', 'ndjson', 'xml'] as $format) {
        $id = (string) $this->postJson(PS_API.'/exports', ['resource' => 'products', 'format' => $format])->json('data.id');
        $body = $this->get(PS_API.'/tasks/'.$id.'/download')->assertOk()->streamedContent();

        match ($format) {
            'json' => expect(json_decode($body, true, 512, JSON_THROW_ON_ERROR)[0]['sku'])->toBe('P-1'),
            'ndjson' => expect(json_decode(trim($body), true, 512, JSON_THROW_ON_ERROR)['name'])->toBe('Vite & dado'),
            'xml' => expect((string) simplexml_load_string($body)->row->name)->toBe('Vite & dado'),
        };
    }
});

test('an export larger than the plan ceiling is refused before it is queued', function (): void {
    Queue::fake();
    psLimits($this->tenant, ['max_export_rows' => 1]);
    psContact($this->tenant);
    psContact($this->tenant);

    $this->postJson(PS_API.'/exports', ['resource' => 'contacts', 'format' => 'csv'])->assertStatus(422)->assertJsonPath('code', 'export_too_large');
    Queue::assertNothingPushed();
});

test('a tenant with too many waiting tasks is refused with 429', function (): void {
    Queue::fake();
    config(['scalability.tasks.max_queued' => 2]);
    psTask($this->tenant, $this->actor);
    psTask($this->tenant, $this->actor, ['status' => TaskStatus::Processing->value]);

    $this->postJson(PS_API.'/exports', ['resource' => 'contacts', 'format' => 'csv'])->assertStatus(429)->assertJsonPath('code', 'queue_full');
});

test('a user sees only the tasks of the user, newest first, with the cursor of the next page', function (): void {
    $mine = psTask($this->tenant, $this->actor);
    $other = treasuryActor($this, 'accountant');
    $theirs = psTask($this->tenant, $other);
    psTask($this->otherTenant, $this->actor);
    treasuryActAs($this, $this->actor, $this->tenant);

    $list = $this->getJson(PS_API.'/tasks?per_page=1')->assertOk();

    expect(collect($list->json('data'))->pluck('id')->all())->toBe([$mine->id])
        ->and($list->json('meta.has_more'))->toBeFalse()
        ->and($list->json('meta.active_count'))->toBe(1);

    $this->getJson(PS_API.'/tasks/'.$theirs->id)->assertNotFound();
    $this->get(PS_API.'/tasks/'.$theirs->id.'/download')->assertNotFound();
});

test('a pending task is cancelled at once and a running one is asked to stop', function (): void {
    $pending = psTask($this->tenant, $this->actor);
    $running = psTask($this->tenant, $this->actor, ['status' => TaskStatus::Processing->value]);

    $this->postJson(PS_API.'/tasks/'.$pending->id.'/cancel')->assertOk()->assertJsonPath('data.status', 'cancelled');
    $this->postJson(PS_API.'/tasks/'.$running->id.'/cancel')->assertOk()->assertJsonPath('data.status', 'processing')->assertJsonPath('data.cancel_requested', true);

    // A cancelled task is never started by a worker.
    psRun($pending->id);
    expect($pending->refresh()->status)->toBe(TaskStatus::Cancelled);
});

test('a task cancelled while it runs ends as cancelled instead of completed', function (): void {
    psContact($this->tenant);
    $task = psTask($this->tenant, $this->actor, ['total_rows' => 1]);
    app(TaskTracker::class)->requestCancel($task->id);

    psRun($task->id);

    expect($task->refresh()->status)->toBe(TaskStatus::Cancelled);
});

test('a download before the task completes is refused with 409', function (): void {
    $task = psTask($this->tenant, $this->actor);

    $this->get(PS_API.'/tasks/'.$task->id.'/download')->assertStatus(409);
});

test('a worker leaves a task of a tenant at its concurrency limit in the queue and starts it when a slot is free', function (): void {
    psLimits($this->tenant, ['concurrent_heavy_jobs' => 1]);
    $running = psTask($this->tenant, $this->actor, ['status' => TaskStatus::Processing->value]);
    $waiting = psTask($this->tenant, $this->actor);

    $job = (new RunTrackedTaskJob($waiting->id))->withFakeQueueInteractions();
    app()->call([$job, 'handle']);

    $job->assertReleased(15);
    expect($waiting->refresh()->status)->toBe(TaskStatus::Pending);

    BackgroundTask::query()->withoutGlobalScopes()->whereKey($running->id)->toBase()->update(['status' => TaskStatus::Completed->value]);
    psRun($waiting->id);

    expect($waiting->refresh()->status)->toBe(TaskStatus::Completed);
});

test('the quota of a tenant does not slow the tasks of another tenant', function (): void {
    psLimits($this->tenant, ['concurrent_heavy_jobs' => 1]);
    psTask($this->tenant, $this->actor, ['status' => TaskStatus::Processing->value]);
    $otherUser = treasuryActor($this, 'admin', $this->otherTenant);
    $task = psTask($this->otherTenant, $otherUser);

    psRun($task->id);

    expect($task->refresh()->status)->toBe(TaskStatus::Completed);
});

test('a task whose handler keeps failing ends as failed with the cause', function (): void {
    $task = psTask($this->tenant, $this->actor, ['parameters' => ['resource' => 'nope', 'format' => 'csv']]);
    $job = new RunTrackedTaskJob($task->id);

    expect(fn () => app()->call([$job, 'handle']))->toThrow(Throwable::class);
    $job->failed(new RuntimeException('boom'));

    $task->refresh();
    expect($task->status)->toBe(TaskStatus::Failed)->and($task->error_code)->toBe('RuntimeException')->and($task->error_message)->toBe('boom');
});

test('the job retries with exponential backoff and a bounded number of failures', function (): void {
    $job = new RunTrackedTaskJob('x');

    expect($job->backoff())->toBe([10, 60, 300, 900])
        ->and($job->maxExceptions)->toBe(3)
        ->and($job->retryUntil()->getTimestamp())->toBeGreaterThan(now()->addHours(5)->getTimestamp());
});

test('an import creates the valid rows, rejects the others and offers the error report', function (): void {
    psContact($this->tenant, ['vat_number' => 'IT00000000001']);
    $csv = "company_name,email,vat_number,country\n"
        ."Nuova Srl,nuova@example.test,IT11111111111,IT\n"
        .",senza-nome@example.test,,IT\n"
        ."Doppia Srl,doppia@example.test,IT00000000001,IT\n"
        ."Ripetuta Srl,ripetuta@example.test,IT11111111111,IT\n"
        ."Ultima Srl,ultima@example.test,IT22222222222,CH\n";

    $response = $this->post(PS_API.'/imports', ['target' => 'contacts', 'file' => UploadedFile::fake()->createWithContent('contatti.csv', $csv)], ['Accept' => 'application/json'])->assertStatus(202);
    $task = BackgroundTask::query()->findOrFail($response->json('data.id'));

    expect($task->status)->toBe(TaskStatus::Completed)
        ->and($task->result)->toMatchArray(['processed' => 5, 'imported' => 2, 'rejected' => 3])
        ->and($task->failed_rows)->toBe(3)
        ->and($task->error_report_path)->not->toBeNull();

    $report = $this->get(PS_API.'/tasks/'.$task->id.'/errors')->assertOk()->streamedContent();
    expect($report)->toContain('line,error')->toContain('3,')->toContain('4,')->toContain('5,')
        ->and(DB::table('contacts')->where('tenant_id', $this->tenant->id)->where('company_name', 'Nuova Srl')->exists())->toBeTrue()
        ->and(DB::table('contacts')->where('tenant_id', $this->otherTenant->id)->count())->toBe(0);

    // The uploaded file is removed once it is processed.
    expect(Storage::disk('ps-tasks')->allFiles('background-tasks/'.$this->tenant->id.'/uploads'))->toBe([]);
});

test('an import above the batch ceiling of the plan is refused and its upload removed', function (): void {
    Queue::fake();
    psLimits($this->tenant, ['max_batch_rows' => 2]);
    $csv = "sku,name\nA,Uno\nB,Due\nC,Tre\n";

    $this->post(PS_API.'/imports', ['target' => 'products', 'file' => UploadedFile::fake()->createWithContent('prodotti.csv', $csv)], ['Accept' => 'application/json'])
        ->assertStatus(413)->assertJsonPath('code', 'batch_too_large');

    expect(Storage::disk('ps-tasks')->allFiles())->toBe([]);
    Queue::assertNothingPushed();
});

test('a product import rejects an existing SKU and keeps the column defaults of empty cells', function (): void {
    psProduct($this->tenant, ['sku' => 'DUP-1']);
    $csv = "sku,name,sale_price,tax_rate\nDUP-1,Esistente,10,22\nNEW-1,Nuovo,,\n";

    $id = (string) $this->post(PS_API.'/imports', ['target' => 'products', 'file' => UploadedFile::fake()->createWithContent('p.csv', $csv)], ['Accept' => 'application/json'])->json('data.id');
    $created = DB::table('products')->where('tenant_id', $this->tenant->id)->where('sku', 'NEW-1')->first();

    expect(BackgroundTask::query()->findOrFail($id)->result)->toMatchArray(['imported' => 1, 'rejected' => 1])
        ->and((float) $created->tax_rate)->toBe(22.0);
});

test('a reader of the tenant cannot import contacts', function (): void {
    Queue::fake();
    treasuryActAs($this, treasuryActor($this, 'accountant_readonly'), $this->tenant);

    $this->post(PS_API.'/imports', ['target' => 'contacts', 'file' => UploadedFile::fake()->createWithContent('c.csv', "company_name\nX\n")], ['Accept' => 'application/json'])->assertForbidden();
});

test('expired tasks are pruned with their files and abandoned tasks are failed', function (): void {
    $disk = Storage::disk('ps-tasks');
    $disk->put('background-tasks/old/file.csv', 'x');
    $expired = psTask($this->tenant, $this->actor, ['status' => TaskStatus::Completed->value, 'artifact_disk' => 'ps-tasks', 'artifact_path' => 'background-tasks/old/file.csv', 'expires_at' => now()->subDay()]);
    $abandoned = psTask($this->tenant, $this->actor, ['status' => TaskStatus::Processing->value]);
    BackgroundTask::query()->withoutGlobalScopes()->whereKey($abandoned->id)->toBase()->update(['updated_at' => now()->subDays(2)]);

    $this->artisan('scalability:prune-tasks')->assertSuccessful();

    expect(BackgroundTask::query()->withoutGlobalScopes()->withTrashed()->find($expired->id))->toBeNull()
        ->and($disk->exists('background-tasks/old/file.csv'))->toBeFalse()
        ->and($abandoned->refresh()->status)->toBe(TaskStatus::Failed)
        ->and($abandoned->error_code)->toBe('abandoned');
});
