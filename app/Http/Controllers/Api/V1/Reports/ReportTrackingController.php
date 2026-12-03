<?php

declare(strict_types=1);

namespace App\Http\Controllers\Api\V1\Reports;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\EmailBlacklist;
use App\Models\NotificationPreference;
use App\Models\ScheduledReportAuditLog;
use App\Models\ScheduledReportDelivery;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Public signed tracking and one-click unsubscribe endpoints for scheduled ERP daily reports.
 */
final class ReportTrackingController extends Controller
{
    use ApiResponse;

    /**
     * @var list<string>
     */
    private const ALLOWED_CLICK_PREFIXES = [
        '/dashboard',
        '/sales/invoices',
        '/settings/notifications',
        '/crm',
        '/inventory',
        '/field-service',
        '/appointments',
    ];

    /**
     * 1x1 transparent GIF encoded in base64 (ASCII-safe for static AST analysers).
     */
    private const TRANSPARENT_GIF_BASE64 = 'R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7';

    #[OA\Get(
        path: '/api/v1/reports/unsubscribe/{preference}',
        operationId: 'reportsUnsubscribeGet',
        description: 'Public: authenticated by the signature of the URL.',
        summary: 'One-click unsubscribe from the scheduled report mail',
        security: [],
        tags: ['Scheduled Reports'],
        parameters: [
            new OA\Parameter(name: 'preference', in: 'path', required: true, schema: new OA\Schema(type: 'string')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Unsubscribed'),
            new OA\Response(response: 403, description: 'Invalid or expired signature'),
            new OA\Response(response: 404, description: 'Preference not found'),
        ]
    )]
    #[OA\Post(
        path: '/api/v1/reports/unsubscribe/{preference}',
        operationId: 'reportsUnsubscribePost',
        description: 'Public: authenticated by the signature of the URL.',
        summary: 'One-click unsubscribe (RFC 8058) from the scheduled report mail',
        security: [],
        tags: ['Scheduled Reports'],
        parameters: [
            new OA\Parameter(name: 'preference', in: 'path', required: true, schema: new OA\Schema(type: 'string')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Unsubscribed'),
            new OA\Response(response: 403, description: 'Invalid or expired signature'),
            new OA\Response(response: 404, description: 'Preference not found'),
        ]
    )]
    public function unsubscribe(Request $request, string $preference): JsonResponse
    {
        if (! $request->hasValidSignature()) {
            return $this->problemDetailsResponse('Forbidden', 'Invalid or expired unsubscribe signature.', Response::HTTP_FORBIDDEN);
        }

        $pref = NotificationPreference::query()
            ->withoutGlobalScopes()
            ->whereKey($preference)
            ->where('channel', NotificationPreference::CHANNEL_ERP_REPORT)
            ->with('user')
            ->first();

        if ($pref === null) {
            return $this->problemDetailsResponse('Not Found', 'Notification preference not found.', Response::HTTP_NOT_FOUND);
        }

        $pref->update([
            'enabled' => false,
            'unsubscribed_at' => now(),
        ]);

        $email = $pref->user?->email;
        if (is_string($email) && $email !== '') {
            EmailBlacklist::query()->updateOrCreate(
                [
                    'tenant_id' => $pref->tenant_id,
                    'email' => strtolower(trim($email)),
                ],
                [
                    'reason' => EmailBlacklist::REASON_UNSUBSCRIBED,
                    'notes' => 'One-click unsubscribe from scheduled ERP daily report',
                ]
            );
        }

        ScheduledReportAuditLog::query()->create([
            'tenant_id' => $pref->tenant_id,
            'user_id' => $pref->user_id,
            'event_type' => ScheduledReportAuditLog::EVENT_UNSUBSCRIBED,
            'recipient_email' => $email,
            'ip_address' => $request->ip(),
            'user_agent' => mb_substr((string) $request->userAgent(), 0, 500),
            'occurred_at' => now(),
        ]);

        return $this->successResponse(
            data: ['unsubscribed' => true, 'preference_id' => $pref->id],
            message: 'You have been unsubscribed from scheduled ERP daily reports.'
        );
    }

    /**
     * Track email open via 1x1 transparent GIF pixel.
     *
     * @response 200 scenario="Transparent 1x1 tracking pixel" string
     */
    #[OA\Get(
        path: '/api/v1/reports/track/open/{delivery}',
        operationId: 'reportsTrackOpen',
        description: 'Public: the UUID of the delivery is the credential.',
        summary: 'Open tracking pixel of a scheduled report mail',
        security: [],
        tags: ['Scheduled Reports'],
        parameters: [
            new OA\Parameter(name: 'delivery', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Transparent 1x1 GIF'),
        ]
    )]
    public function trackOpen(Request $request, string $delivery): Response
    {
        if (! $request->hasValidSignature()) {
            abort(Response::HTTP_FORBIDDEN);
        }

        $record = ScheduledReportDelivery::query()->withoutGlobalScopes()->whereKey($delivery)->first();

        if ($record !== null) {
            $record->increment('open_count');
            $record->update([
                'opened_at' => $record->opened_at ?? now(),
                'status' => $record->clicked_at === null ? ScheduledReportDelivery::STATUS_OPENED : $record->status,
            ]);

            ScheduledReportAuditLog::query()->create([
                'tenant_id' => $record->tenant_id,
                'user_id' => $record->user_id,
                'delivery_id' => $record->id,
                'event_type' => ScheduledReportAuditLog::EVENT_EMAIL_OPENED,
                'recipient_email' => $record->recipient_email,
                'period_key' => $record->period_key,
                'ip_address' => $request->ip(),
                'user_agent' => mb_substr((string) $request->userAgent(), 0, 500),
                'occurred_at' => now(),
            ]);
        }

        return response((string) base64_decode(self::TRANSPARENT_GIF_BASE64, true), Response::HTTP_OK, [
            'Content-Type' => 'image/gif',
            'Cache-Control' => 'no-store, no-cache, must-revalidate, max-age=0',
            'Pragma' => 'no-cache',
        ]);
    }

    #[OA\Get(
        path: '/api/v1/reports/track/click/{delivery}',
        operationId: 'reportsTrackClick',
        description: 'Public: the UUID of the delivery is the credential.',
        summary: 'Click tracking redirect of a scheduled report mail',
        security: [],
        tags: ['Scheduled Reports'],
        parameters: [
            new OA\Parameter(name: 'delivery', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        responses: [
            new OA\Response(response: 302, description: 'Redirect to an allowed application page'),
            new OA\Response(response: 404, description: 'Delivery not found'),
        ]
    )]
    public function trackClick(Request $request, string $delivery): RedirectResponse
    {
        if (! $request->hasValidSignature()) {
            abort(Response::HTTP_FORBIDDEN);
        }

        $targetPath = $this->sanitizeTargetPath((string) $request->query('target', '/dashboard'));
        $frontendUrl = rtrim((string) config('app.frontend_url', 'https://localhost:4200'), '/');
        $redirectUrl = $frontendUrl.$targetPath;

        $record = ScheduledReportDelivery::query()->withoutGlobalScopes()->whereKey($delivery)->first();

        if ($record !== null) {
            $record->increment('click_count');
            $record->update([
                'clicked_at' => $record->clicked_at ?? now(),
                'status' => ScheduledReportDelivery::STATUS_CLICKED,
            ]);

            ScheduledReportAuditLog::query()->create([
                'tenant_id' => $record->tenant_id,
                'user_id' => $record->user_id,
                'delivery_id' => $record->id,
                'event_type' => ScheduledReportAuditLog::EVENT_LINK_CLICKED,
                'recipient_email' => $record->recipient_email,
                'period_key' => $record->period_key,
                'ip_address' => $request->ip(),
                'user_agent' => mb_substr((string) $request->userAgent(), 0, 500),
                'metadata' => ['target' => $targetPath],
                'occurred_at' => now(),
            ]);
        }

        return redirect()->away($redirectUrl);
    }

    private function sanitizeTargetPath(string $target): string
    {
        $trimmed = trim($target);
        if ($trimmed === '' || str_starts_with($trimmed, 'http://') || str_starts_with($trimmed, 'https://') || str_starts_with($trimmed, '//')) {
            return '/dashboard';
        }

        foreach (self::ALLOWED_CLICK_PREFIXES as $prefix) {
            if ($trimmed === $prefix || str_starts_with($trimmed, $prefix.'/')) {
                return $trimmed;
            }
        }

        return '/dashboard';
    }
}
