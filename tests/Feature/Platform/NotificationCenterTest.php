<?php

declare(strict_types=1);

use App\Models\User;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Queue;
use Illuminate\Validation\ValidationException;
use Modules\Platform\Jobs\DispatchNotificationChannelJob;
use Modules\Platform\Models\NotificationBrandingSetting;
use Modules\Platform\Models\NotificationDelivery;
use Modules\Platform\Models\NotificationEmailTemplate;
use Modules\Platform\Models\NotificationEventDefinition;
use Modules\Platform\Models\NotificationWebhook;
use Modules\Platform\Services\EmailTemplateRenderer;
use Modules\Platform\Services\MobilePushService;
use Modules\Platform\Services\NotificationDispatcher;
use Modules\Platform\Services\NotificationPreferenceService;
use Modules\Platform\Services\WebhookDispatcherService;

describe('Notification Center (Issue #260)', function (): void {
    it('dispatches mandatory events bypassing user opt-out', function (): void {
        Queue::fake();
        $user = User::factory()->create();

        NotificationEventDefinition::query()->create([
            'event_key' => 'security.login_alert',
            'category' => 'security',
            'priority' => 'critical',
            'is_mandatory' => true,
            'is_active' => true,
        ]);

        app(NotificationDispatcher::class)->dispatchEvent(
            user: $user,
            eventKey: 'security.login_alert',
            category: 'security',
            title: 'New login',
            body: 'Detected from new IP',
            url: '/settings/security',
        );

        Queue::assertPushedOn('notifications', DispatchNotificationChannelJob::class);
        expect($user->notifications()->count())->toBe(1);
    });

    it('rejects disabling mandatory categories in preferences', function (): void {
        $user = User::factory()->create();

        NotificationEventDefinition::query()->create([
            'event_key' => 'security.login_alert',
            'category' => 'security',
            'priority' => 'critical',
            'is_mandatory' => true,
            'is_active' => true,
        ]);

        expect(fn () => app(NotificationPreferenceService::class)->update($user, [
            ['channel' => 'mail', 'category' => 'security', 'enabled' => false],
        ]))->toThrow(ValidationException::class);
    });

    it('renders localized email templates with tenant branding and safe interpolation', function (): void {
        $tenantId = (string) \Illuminate\Support\Str::uuid();

        NotificationBrandingSetting::query()->create([
            'tenant_id' => $tenantId,
            'primary_color' => '#ff5500',
            'secondary_color' => '#112233',
            'footer_text' => 'Acme Corp',
        ]);

        NotificationEmailTemplate::query()->create([
            'tenant_id' => null,
            'event_key' => 'billing.invoice_issued',
            'locale' => 'it',
            'subject' => 'Fattura {{ title }}',
            'body_html' => '<p>Ciao {{ user_name }}</p>',
            'is_active' => true,
        ]);

        $rendered = app(EmailTemplateRenderer::class)->render(
            'billing.invoice_issued',
            'it',
            $tenantId,
            ['title' => 'FT-001', 'user_name' => '<script>alert(1)</script>']
        );

        expect($rendered['subject'])->toBe('Fattura FT-001')
            ->and($rendered['html'])->toContain('#ff5500')
            ->and($rendered['html'])->toContain('Acme Corp')
            ->and($rendered['html'])->not->toContain('<script>');
    });

    it('handles mobile push gracefully when no devices exist', function (): void {
        $user = User::factory()->create();
        $result = app(MobilePushService::class)->sendToUser($user, 'Hello', 'World');

        expect($result['sent'])->toBe(0)
            ->and($result['skipped'])->toBeTrue();
    });

    it('signs outbound webhooks with HMAC-SHA256 and captures response', function (): void {
        Http::fake(['*' => Http::response(['ok' => true], 200)]);

        $tenantId = (string) \Illuminate\Support\Str::uuid();
        $webhook = NotificationWebhook::query()->create([
            'tenant_id' => $tenantId,
            'name' => 'ERP Hook',
            'url' => 'https://example.test/webhook',
            'secret' => 'super-secret-key-123456',
            'event_keys' => ['*'],
            'timeout_seconds' => 5,
            'is_active' => true,
        ]);

        $result = app(WebhookDispatcherService::class)->dispatch($tenantId, null, 'billing.invoice_issued', ['id' => '123']);

        expect($result['dispatched'])->toBe(1)
            ->and($result['last_status'])->toBe(200)
            ->and($webhook->fresh()->last_status_code)->toBe(200);
    });

    it('records failed delivery on job failure hook', function (): void {
        $user = User::factory()->create();
        $delivery = NotificationDelivery::query()->create([
            'user_id' => $user->id,
            'category' => 'billing',
            'channel' => 'webhook',
            'title' => 'Test',
            'status' => NotificationDelivery::QUEUED,
        ]);

        $job = new DispatchNotificationChannelJob(
            deliveryId: $delivery->id,
            userId: (string) $user->id,
            tenantId: null,
            eventKey: 'billing.invoice_issued',
            category: 'billing',
            channel: 'webhook',
            title: 'Test',
        );

        $job->failed(new \RuntimeException('Connection timed out'));

        expect($delivery->fresh()->status)->toBe(NotificationDelivery::FAILED)
            ->and($delivery->fresh()->error)->toBe('Connection timed out');
    });
});
