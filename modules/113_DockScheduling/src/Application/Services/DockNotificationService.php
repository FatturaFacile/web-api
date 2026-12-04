<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Services;

use App\Contracts\Sms\SmsGateway;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Mail;
use Modules\DockScheduling\Application\Contracts\DockNotificationChannel;
use Modules\DockScheduling\Models\DockAppointment;
use Modules\DockScheduling\Models\LoadingDock;
use Modules\DockScheduling\Models\YardMovement;
use Throwable;

/**
 * Tells the driver where to go: the call to the dock is sent on the channels the operator picked (SMS, WhatsApp, yard display), in the language of the driver,
 * and every dispatch - delivered, queued or failed - is appended to the notification log of the yard movement. A channel that fails never blocks the call.
 */
final class DockNotificationService
{
    public const array Channels = ['sms', 'whatsapp', 'display'];

    /**
     * @param  iterable<DockNotificationChannel>  $channels
     */
    public function __construct(private readonly DockSchedulingDictionary $dictionary, private readonly iterable $channels) {}

    /**
     * @param  list<string>  $requested
     * @return list<array<string, mixed>> the entries added to the log
     */
    public function callToDock(DockAppointment $appointment, YardMovement $movement, LoadingDock $dock, array $requested): array
    {
        $message = $this->dictionary->text($appointment->driver_language, 'DOCK_SCHEDULING.NOTIFY.CALL_TO_DOCK', [
            'plate' => (string) $appointment->tractor_plate,
            'dock' => $dock->code,
            'reference' => $appointment->booking_reference,
        ]);

        $entries = [];

        foreach ($this->channels as $channel) {
            if (! in_array($channel->name(), $requested, true)) {
                continue;
            }

            try {
                $result = $channel->send($appointment, $message);
            } catch (Throwable $exception) {
                Log::warning('Dock call notification failed', ['channel' => $channel->name(), 'appointment' => $appointment->id, 'error' => $exception->getMessage()]);
                $result = ['status' => 'failed', 'detail' => 'channel_error'];
            }

            $entries[] = ['channel' => $channel->name(), 'status' => $result['status'], 'detail' => $result['detail'], 'message' => $message, 'dock' => $dock->code, 'sent_at' => now()->toIso8601String()];
        }

        $movement->notification_log = array_merge((array) $movement->notification_log, $entries);
        $movement->save();

        return $entries;
    }

    /**
     * Sends the carrier self-booking link to the driver by e-mail and SMS (the ones he has), in his language. A failing channel is logged and skipped.
     *
     * @return list<string> the channels used
     */
    public function sendBookingLink(DockAppointment $appointment, string $path): array
    {
        $url = rtrim((string) config('app.frontend_url'), '/').$path;
        $locale = $appointment->driver_language;
        $subject = $this->dictionary->text($locale, 'DOCK_SCHEDULING.NOTIFY.BOOKING_LINK_SUBJECT', ['reference' => $appointment->booking_reference]);
        $body = $this->dictionary->text($locale, 'DOCK_SCHEDULING.NOTIFY.BOOKING_LINK', ['reference' => $appointment->booking_reference, 'link' => $url]);
        $used = [];

        if (filled($appointment->driver_email)) {
            try {
                Mail::raw($body, static function ($message) use ($appointment, $subject): void {
                    $message->to((string) $appointment->driver_email)->subject($subject);
                });
                $used[] = 'email';
            } catch (Throwable $exception) {
                Log::warning('Dock booking link e-mail failed', ['appointment' => $appointment->id, 'error' => $exception->getMessage()]);
            }
        }

        if (filled($appointment->driver_phone) && app()->bound(SmsGateway::class)) {
            try {
                app(SmsGateway::class)->send((string) $appointment->driver_phone, $body);
                $used[] = 'sms';
            } catch (Throwable $exception) {
                Log::warning('Dock booking link SMS failed', ['appointment' => $appointment->id, 'error' => $exception->getMessage()]);
            }
        }

        return $used;
    }

    /**
     * The default channels: SMS over the SMS gateway of the platform, WhatsApp queued for the provider adapter, and the yard display.
     *
     * @return list<DockNotificationChannel>
     */
    public static function defaultChannels(): array
    {
        return [
            new class implements DockNotificationChannel
            {
                public function name(): string
                {
                    return 'sms';
                }

                public function send(DockAppointment $appointment, string $message): array
                {
                    if (blank($appointment->driver_phone)) {
                        return ['status' => 'skipped', 'detail' => 'no_phone'];
                    }

                    if (! app()->bound(SmsGateway::class)) {
                        return ['status' => 'failed', 'detail' => 'sms_gateway_not_configured'];
                    }

                    app(SmsGateway::class)->send((string) $appointment->driver_phone, $message);

                    return ['status' => 'sent', 'detail' => 'sms_gateway'];
                }
            },
            new class implements DockNotificationChannel
            {
                public function name(): string
                {
                    return 'whatsapp';
                }

                public function send(DockAppointment $appointment, string $message): array
                {
                    return blank($appointment->driver_phone) ? ['status' => 'skipped', 'detail' => 'no_phone'] : ['status' => 'queued', 'detail' => 'whatsapp_outbox'];
                }
            },
            new class implements DockNotificationChannel
            {
                public function name(): string
                {
                    return 'display';
                }

                public function send(DockAppointment $appointment, string $message): array
                {
                    return ['status' => 'displayed', 'detail' => 'yard_display'];
                }
            },
        ];
    }
}
