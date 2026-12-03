<?php

declare(strict_types=1);

namespace Modules\Platform\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Str;
use Modules\Platform\Models\NotificationWebhook;
use Modules\Platform\Services\WebhookDispatcherService;

/**
 * CRUD and test-trigger endpoints for outbound notification webhooks.
 */
final class NotificationWebhookController extends Controller
{
    public function __construct(private readonly WebhookDispatcherService $dispatcher) {}

    public function index(Request $request): JsonResponse
    {
        $tenantId = $request->user()?->tenant_id;
        $webhooks = NotificationWebhook::query()
            ->when($tenantId !== null, fn ($q) => $q->where('tenant_id', $tenantId))
            ->orderByDesc('created_at')
            ->get();

        return response()->json(['data' => $webhooks]);
    }

    public function store(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'name' => ['required', 'string', 'max:120'],
            'url' => ['required', 'url', 'max:500'],
            'secret' => ['nullable', 'string', 'min:16', 'max:120'],
            'event_keys' => ['nullable', 'array'],
            'event_keys.*' => ['string', 'max:100'],
            'timeout_seconds' => ['sometimes', 'integer', 'min:1', 'max:30'],
            'is_active' => ['sometimes', 'boolean'],
        ]);

        $webhook = NotificationWebhook::query()->create([
            'tenant_id' => $request->user()?->tenant_id,
            'user_id' => $request->user()?->id,
            'name' => $validated['name'],
            'url' => $validated['url'],
            'secret' => $validated['secret'] ?? Str::random(32),
            'event_keys' => $validated['event_keys'] ?? ['*'],
            'timeout_seconds' => $validated['timeout_seconds'] ?? 10,
            'is_active' => $validated['is_active'] ?? true,
        ]);

        return response()->json(['data' => $webhook], 201);
    }

    public function update(Request $request, string $id): JsonResponse
    {
        $webhook = NotificationWebhook::query()->findOrFail($id);
        $validated = $request->validate([
            'name' => ['sometimes', 'string', 'max:120'],
            'url' => ['sometimes', 'url', 'max:500'],
            'event_keys' => ['nullable', 'array'],
            'event_keys.*' => ['string', 'max:100'],
            'timeout_seconds' => ['sometimes', 'integer', 'min:1', 'max:30'],
            'is_active' => ['sometimes', 'boolean'],
        ]);

        $webhook->update($validated);

        return response()->json(['data' => $webhook->fresh()]);
    }

    public function destroy(string $id): JsonResponse
    {
        $webhook = NotificationWebhook::query()->findOrFail($id);
        $webhook->delete();

        return response()->json(null, 204);
    }

    public function test(string $id): JsonResponse
    {
        $webhook = NotificationWebhook::query()->findOrFail($id);
        $result = $this->dispatcher->sendToWebhook($webhook, 'platform.webhook.test', [
            'message' => 'Test webhook event from FatturaFacile Notification Center',
        ]);

        return response()->json(['data' => $result], $result['ok'] ? 200 : 502);
    }
}
