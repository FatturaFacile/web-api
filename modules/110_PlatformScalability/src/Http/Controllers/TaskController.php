<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Storage;
use Modules\PlatformScalability\Http\Requests\StartExportRequest;
use Modules\PlatformScalability\Http\Requests\StartImportRequest;
use Modules\PlatformScalability\Http\Resources\BackgroundTaskResource;
use Modules\PlatformScalability\Models\BackgroundTask;
use Modules\PlatformScalability\Services\ScaleLimits;
use Modules\PlatformScalability\Services\TaskDispatcher;
use Modules\PlatformScalability\Services\TaskTracker;
use Modules\PlatformScalability\Support\ScalabilityException;
use Modules\PlatformScalability\Support\TaskStatus;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * The task center API: start an export or an import, poll the tasks of the user, cancel a task, download its artifact or its error report.
 * A user only sees the tasks that user started.
 */
final class TaskController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/platform/tasks', operationId: 'platformTaskList', summary: 'Background tasks of the signed in user, newest first (cursor paginated)', security: self::SECURITY, tags: ['Platform'], responses: [new OA\Response(response: 200, description: 'Tasks')])]
    public function index(Request $request): JsonResponse
    {
        $perPage = max(1, min(100, (int) $request->query('per_page', 20)));
        $query = BackgroundTask::query()->where('user_id', $request->user()?->getKey())->orderByDesc('created_at')->orderByDesc('id');

        if (in_array($request->query('status'), array_column(TaskStatus::cases(), 'value'), true)) {
            $query->where('status', $request->query('status'));
        }

        if (is_string($request->query('type')) && $request->query('type') !== '') {
            $query->where('type', $request->query('type'));
        }

        $page = $query->cursorPaginate($perPage);
        $tenantId = (string) app(TenantContext::class)->getTenantId();

        return $this->successResponse(BackgroundTaskResource::collection($page->items())->resolve($request), (string) __('scalability.messages.tasks_loaded'), 200, [
            'next_cursor' => $page->nextCursor()?->encode(),
            'has_more' => $page->hasMorePages(),
            'active_count' => BackgroundTask::query()->where('user_id', $request->user()?->getKey())->whereIn('status', TaskStatus::activeValues())->count(),
            'concurrent_heavy_jobs' => app(ScaleLimits::class)->forTenant($tenantId)['concurrent_heavy_jobs'],
        ]);
    }

    #[OA\Get(path: '/api/v1/platform/tasks/{task}', operationId: 'platformTaskShow', summary: 'One background task (poll for progress)', security: self::SECURITY, tags: ['Platform'], responses: [new OA\Response(response: 200, description: 'Task'), new OA\Response(response: 404, description: 'Unknown task')])]
    public function show(Request $request, string $task): JsonResponse
    {
        return $this->successResponse((new BackgroundTaskResource($this->own($request, $task)))->resolve($request), (string) __('scalability.messages.task_loaded'));
    }

    #[OA\Post(path: '/api/v1/platform/tasks/{task}/cancel', operationId: 'platformTaskCancel', summary: 'Cancel a pending or running task', security: self::SECURITY, tags: ['Platform'], responses: [new OA\Response(response: 200, description: 'Cancellation requested')])]
    public function cancel(Request $request, string $task, TaskTracker $tracker): JsonResponse
    {
        $record = $this->own($request, $task);

        if (! $record->status->isFinal()) {
            // A task that never started is cancelled at once; a running one stops at its next check.
            $record->status === TaskStatus::Pending ? $tracker->cancel((string) $record->getKey()) : $tracker->requestCancel((string) $record->getKey());
        }

        return $this->successResponse((new BackgroundTaskResource($record->refresh()))->resolve($request), (string) __('scalability.messages.task_cancel_requested'));
    }

    #[OA\Post(path: '/api/v1/platform/exports', operationId: 'platformExportStart', summary: 'Start a background export (csv, json, ndjson, xml)', security: self::SECURITY, tags: ['Platform'], responses: [new OA\Response(response: 202, description: 'Task accepted'), new OA\Response(response: 429, description: 'Quota exceeded')])]
    public function export(StartExportRequest $request, TaskDispatcher $dispatcher): JsonResponse
    {
        $parameters = array_filter($request->safe()->only(['resource', 'format', 'search', 'filter', 'from', 'to']), static fn ($value): bool => $value !== null);
        $outcome = $dispatcher->dispatch('export', $parameters, $this->userId($request), (string) __('scalability.titles.export', ['resource' => $parameters['resource']]), $this->idempotencyKey($request));

        return $this->successResponse((new BackgroundTaskResource($outcome['task']))->resolve($request), (string) __('scalability.messages.task_accepted'), $outcome['created'] ? 202 : 200);
    }

    #[OA\Post(path: '/api/v1/platform/imports', operationId: 'platformImportStart', summary: 'Upload a CSV and start a background import', security: self::SECURITY, tags: ['Platform'], responses: [new OA\Response(response: 202, description: 'Task accepted'), new OA\Response(response: 413, description: 'Batch too large')])]
    public function import(StartImportRequest $request, TaskDispatcher $dispatcher): JsonResponse
    {
        $tenantId = (string) app(TenantContext::class)->getTenantId();
        $key = $this->idempotencyKey($request);
        $file = $request->file('file');

        if ($file === null) {
            throw ScalabilityException::payloadTooLarge((int) config('scalability.tasks.max_upload_kb', 51_200));
        }

        // Replaying the same Idempotency-Key must not store the file again.
        $disk = Storage::disk((string) config('scalability.tasks.disk'));
        $path = $disk->putFileAs(trim((string) config('scalability.tasks.directory'), '/').'/'.$tenantId.'/uploads', $file, bin2hex(random_bytes(12)).'.csv');

        if (! is_string($path)) {
            throw ScalabilityException::artifactGone();
        }

        $target = (string) $request->validated('target');

        try {
            $outcome = $dispatcher->dispatch('import.'.$target, ['target' => $target, 'original_name' => $file->getClientOriginalName()], $this->userId($request), (string) __('scalability.titles.import', ['resource' => $target]), $key, $path);
        } catch (ScalabilityException $exception) {
            $disk->delete($path);

            throw $exception;
        }

        if (! $outcome['created']) {
            $disk->delete($path);
        }

        return $this->successResponse((new BackgroundTaskResource($outcome['task']))->resolve($request), (string) __('scalability.messages.task_accepted'), $outcome['created'] ? 202 : 200);
    }

    #[OA\Get(path: '/api/v1/platform/tasks/{task}/download', operationId: 'platformTaskDownload', summary: 'Download the artifact of a completed task (streamed)', security: self::SECURITY, tags: ['Platform'], responses: [new OA\Response(response: 200, description: 'File'), new OA\Response(response: 409, description: 'Not ready')])]
    public function download(Request $request, string $task): StreamedResponse
    {
        $record = $this->own($request, $task);

        if ($record->status !== TaskStatus::Completed || ! $record->hasArtifact()) {
            throw ScalabilityException::notReady();
        }

        return $this->file((string) $record->artifact_disk, (string) $record->artifact_path, (string) ($record->artifact_name ?? 'download'), (string) ($record->artifact_mime ?? 'application/octet-stream'));
    }

    #[OA\Get(path: '/api/v1/platform/tasks/{task}/errors', operationId: 'platformTaskErrors', summary: 'Download the error report (rejected rows) of a task', security: self::SECURITY, tags: ['Platform'], responses: [new OA\Response(response: 200, description: 'CSV')])]
    public function errors(Request $request, string $task): StreamedResponse
    {
        $record = $this->own($request, $task);

        if ($record->error_report_path === null) {
            throw ScalabilityException::notReady();
        }

        return $this->file((string) config('scalability.tasks.disk'), $record->error_report_path, 'errors-'.$record->getKey().'.csv', 'text/csv');
    }

    private function own(Request $request, string $task): BackgroundTask
    {
        return BackgroundTask::query()->where('user_id', $request->user()?->getKey())->whereKey($task)->firstOrFail();
    }

    private function file(string $diskName, string $path, string $name, string $mime): StreamedResponse
    {
        $disk = Storage::disk($diskName);

        $stream = $disk->exists($path) ? $disk->readStream($path) : null;

        if (! is_resource($stream)) {
            throw ScalabilityException::artifactGone();
        }

        return response()->streamDownload(static function () use ($stream): void {
            fpassthru($stream);
            fclose($stream);
        }, $name, ['Content-Type' => $mime, 'Cache-Control' => 'no-store']);
    }

    private function userId(Request $request): ?string
    {
        $id = $request->user()?->getKey();

        return $id === null ? null : (string) $id;
    }

    private function idempotencyKey(Request $request): ?string
    {
        $key = $request->header('Idempotency-Key');

        return is_string($key) && $key !== '' ? mb_substr($key, 0, 120) : null;
    }
}
