<?php

declare(strict_types=1);

namespace Modules\Observability\Alerting;

use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Mail;
use Modules\Observability\Domain\Enums\NotificationChannelType;
use Throwable;

/**
 * Delivers an alert (opened, reminder, resolved) to the channels of a rule: e-mail, generic webhook, Slack and Microsoft Teams. A failing channel
 * never stops the others and never fails the evaluation; the outcome of each delivery is returned for the logs.
 */
final class AlertNotifier
{
    /**
     * @param  list<array{type: string, target: string}>  $channels
     * @param  array<string, mixed>  $alert  event, title, severity, metric, observed_value, threshold, component, incident_id, runbook_id, opened_at, resolved_at
     * @return array<string, bool> channel label => delivered
     */
    public function notify(array $channels, array $alert): array
    {
        $outcome = [];

        foreach ($channels as $channel) {
            $type = NotificationChannelType::tryFrom($channel['type']);
            $label = $channel['type'].':'.$this->mask($channel['target']);

            if ($type === null) {
                $outcome[$label] = false;

                continue;
            }

            try {
                $outcome[$label] = match ($type) {
                    NotificationChannelType::Email => $this->email($channel['target'], $alert),
                    NotificationChannelType::Webhook => $this->post($channel['target'], $alert),
                    NotificationChannelType::Slack => $this->post($channel['target'], ['text' => $this->text($alert)]),
                    NotificationChannelType::Teams => $this->post($channel['target'], [
                        '@type' => 'MessageCard',
                        '@context' => 'https://schema.org/extensions',
                        'summary' => (string) $alert['title'],
                        'themeColor' => $alert['severity'] === 'critical' ? 'D13438' : 'F7630C',
                        'text' => $this->text($alert),
                    ]),
                };
            } catch (Throwable $exception) {
                Log::warning('Alert notification failed', ['channel' => $label, 'error' => $exception->getMessage()]);
                $outcome[$label] = false;
            }
        }

        return $outcome;
    }

    /**
     * @param  array<string, mixed>  $alert
     */
    public function text(array $alert): string
    {
        $value = $alert['observed_value'] ?? null;
        $threshold = $alert['threshold'] ?? null;

        return __('observability.alerts.notification_line', [
            'event' => __('observability.alerts.event_'.$alert['event']),
            'severity' => strtoupper((string) $alert['severity']),
            'title' => (string) $alert['title'],
            'value' => $value === null ? '-' : (string) $value,
            'threshold' => $threshold === null ? '-' : (string) $threshold,
        ]);
    }

    /**
     * @param  array<string, mixed>  $alert
     */
    private function email(string $address, array $alert): bool
    {
        if (filter_var($address, FILTER_VALIDATE_EMAIL) === false) {
            return false;
        }

        $subject = __('observability.alerts.email_subject', ['severity' => strtoupper((string) $alert['severity']), 'title' => (string) $alert['title']]);
        Mail::raw($this->text($alert), static function ($message) use ($address, $subject): void {
            $message->to($address)->subject($subject);
        });

        return true;
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function post(string $url, array $payload): bool
    {
        if (! WebhookTargetGuard::isAllowed($url)) {
            return false;
        }

        return Http::timeout(5)
            ->withOptions(['observability_skip' => true, 'allow_redirects' => false])
            ->asJson()
            ->post($url, $payload)
            ->successful();
    }

    private function mask(string $target): string
    {
        if (str_contains($target, '@')) {
            return $target;
        }

        $host = parse_url($target, PHP_URL_HOST);

        return is_string($host) ? $host : 'invalid';
    }
}
