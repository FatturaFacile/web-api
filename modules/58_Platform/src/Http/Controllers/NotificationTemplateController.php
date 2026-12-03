<?php

declare(strict_types=1);

namespace Modules\Platform\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Mail;
use Modules\Platform\Models\NotificationBrandingSetting;
use Modules\Platform\Models\NotificationEmailTemplate;
use Modules\Platform\Services\EmailTemplateRenderer;

/**
 * Manages localized transactional email templates, tenant branding, preview, and test-send.
 */
final class NotificationTemplateController extends Controller
{
    public function __construct(private readonly EmailTemplateRenderer $renderer) {}

    public function index(Request $request): JsonResponse
    {
        $tenantId = $request->user()?->tenant_id;

        $query = NotificationEmailTemplate::query()
            ->where(static function ($q) use ($tenantId): void {
                $q->whereNull('tenant_id');
                if ($tenantId !== null) {
                    $q->orWhere('tenant_id', $tenantId);
                }
            })
            ->when($request->filled('event_key'), fn ($q) => $q->where('event_key', (string) $request->string('event_key')))
            ->when($request->filled('locale'), fn ($q) => $q->where('locale', (string) $request->string('locale')))
            ->orderBy('event_key')
            ->orderBy('locale');

        return response()->json(['data' => $query->get()]);
    }

    public function update(Request $request, string $id): JsonResponse
    {
        $validated = $request->validate([
            'subject' => ['required', 'string', 'max:255'],
            'body_html' => ['required', 'string'],
            'body_text' => ['nullable', 'string'],
            'is_active' => ['sometimes', 'boolean'],
        ]);

        $source = NotificationEmailTemplate::query()->findOrFail($id);
        $tenantId = $request->user()?->tenant_id;

        if ($tenantId !== null && $source->tenant_id === null) {
            $template = NotificationEmailTemplate::query()->updateOrCreate(
                [
                    'tenant_id' => $tenantId,
                    'event_key' => $source->event_key,
                    'locale' => $source->locale,
                ],
                [
                    'subject' => $validated['subject'],
                    'body_html' => $validated['body_html'],
                    'body_text' => $validated['body_text'] ?? null,
                    'is_active' => $validated['is_active'] ?? true,
                ]
            );
        } else {
            $source->update($validated);
            $template = $source->fresh();
        }

        return response()->json(['data' => $template]);
    }

    public function preview(Request $request, string $id): JsonResponse
    {
        $template = NotificationEmailTemplate::query()->findOrFail($id);
        $variables = $request->input('variables', []);
        if (! is_array($variables)) {
            $variables = [];
        }

        $rendered = $this->renderer->render(
            $template->event_key,
            $template->locale,
            $request->user()?->tenant_id,
            array_merge([
                'user_name' => $request->user()?->name ?? 'Demo User',
                'title' => 'Sample Notification',
                'message' => 'This is a preview of your branded transactional email.',
                'deep_link' => '/notifications',
            ], $variables)
        );

        return response()->json(['data' => $rendered]);
    }

    public function testSend(Request $request, string $id): JsonResponse
    {
        $validated = $request->validate([
            'email' => ['nullable', 'email'],
        ]);

        $template = NotificationEmailTemplate::query()->findOrFail($id);
        $recipient = $validated['email'] ?? $request->user()?->email;
        if (! is_string($recipient) || $recipient === '') {
            return response()->json(['message' => 'Recipient email is required.'], 422);
        }

        $rendered = $this->renderer->render(
            $template->event_key,
            $template->locale,
            $request->user()?->tenant_id,
            [
                'user_name' => $request->user()?->name ?? 'Test User',
                'title' => '[TEST] '.$template->subject,
                'message' => 'Test email dispatched from Notification Center.',
                'deep_link' => '/notifications',
            ]
        );

        Mail::html($rendered['html'], function ($message) use ($recipient, $rendered): void {
            $message->to($recipient)->subject('[TEST] '.$rendered['subject']);
        });

        return response()->json(['status' => 'sent', 'recipient' => $recipient]);
    }

    public function branding(Request $request): JsonResponse
    {
        $tenantId = $request->user()?->tenant_id;
        if ($tenantId === null) {
            return response()->json(['data' => null]);
        }

        $branding = NotificationBrandingSetting::query()->firstOrCreate(
            ['tenant_id' => $tenantId],
            ['primary_color' => '#1890ff', 'secondary_color' => '#001529']
        );

        return response()->json(['data' => $branding]);
    }

    public function updateBranding(Request $request): JsonResponse
    {
        $tenantId = $request->user()?->tenant_id;
        if ($tenantId === null) {
            return response()->json(['message' => 'Tenant context required.'], 422);
        }

        $validated = $request->validate([
            'logo_url' => ['nullable', 'url', 'max:500'],
            'primary_color' => ['required', 'string', 'max:20'],
            'secondary_color' => ['required', 'string', 'max:20'],
            'footer_text' => ['nullable', 'string', 'max:1000'],
            'sender_name' => ['nullable', 'string', 'max:120'],
            'sender_email' => ['nullable', 'email', 'max:160'],
        ]);

        $branding = NotificationBrandingSetting::query()->updateOrCreate(
            ['tenant_id' => $tenantId],
            $validated
        );

        return response()->json(['data' => $branding]);
    }
}
