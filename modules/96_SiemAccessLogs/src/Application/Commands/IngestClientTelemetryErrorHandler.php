<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Commands;

use Illuminate\Support\Carbon;
use Illuminate\Support\Str;
use Modules\SiemAccessLogs\Domain\Enums\ErrorSeverity;
use Modules\SiemAccessLogs\Domain\Enums\ServiceComponent;
use Modules\SiemAccessLogs\Domain\Services\PiiRedactor;
use Modules\SiemAccessLogs\Models\SystemTechnicalErrorLog;
use Modules\SiemAccessLogs\Support\ClientContext;
use Throwable;

/**
 * Stores error reports after scrubbing: message, stack trace, route and context are redacted of secrets and personal identifiers, lengths are capped,
 * trace and span ids that are not W3C hex are dropped. Returns the stored records.
 */
final class IngestClientTelemetryErrorHandler
{
    public function __construct(private readonly PiiRedactor $redactor) {}

    /**
     * @return list<SystemTechnicalErrorLog>
     */
    public function handle(IngestClientTelemetryErrorCommand $command): array
    {
        $stored = [];

        foreach (array_slice($command->entries, 0, (int) config('siem.telemetry.max_batch', 100)) as $entry) {
            $component = ServiceComponent::tryFrom((string) ($entry['service_component'] ?? ''));

            if ($component === null || ($command->allowedComponents !== null && ! in_array($component, $command->allowedComponents, true))) {
                continue;
            }

            $severity = ErrorSeverity::tryFrom((string) ($entry['severity'] ?? '')) ?? ErrorSeverity::Error;

            $stored[] = SystemTechnicalErrorLog::query()->create([
                'id' => (string) Str::uuid7(),
                'tenant_id' => $command->tenantId,
                'trace_id' => $this->hex($entry['trace_id'] ?? null, 32),
                'span_id' => $this->hex($entry['span_id'] ?? null, 16),
                'service_component' => $component->value,
                'severity' => $severity->value,
                'exception_class' => ClientContext::truncate($this->nullableString($entry['exception_class'] ?? null), 255),
                'message' => mb_substr($this->redactor->redactString((string) ($entry['message'] ?? '')), 0, (int) config('siem.telemetry.max_message_length', 2000)),
                'stack_trace_sanitized' => $this->stack($entry['stack_trace'] ?? null),
                'request_route' => ClientContext::truncate($this->nullableString($this->redactor->redactString((string) ($entry['request_route'] ?? ''))), 255),
                'http_status_code' => isset($entry['http_status_code']) && is_numeric($entry['http_status_code']) ? (int) $entry['http_status_code'] : null,
                'context_sanitized' => is_array($entry['context'] ?? null) ? $this->redactor->redactArray($entry['context']) : null,
                'occurred_at' => $this->occurredAt($entry['occurred_at'] ?? null),
            ]);
        }

        return $stored;
    }

    private function hex(mixed $value, int $length): ?string
    {
        if (! is_string($value)) {
            return null;
        }

        $value = strtolower($value);

        return preg_match('/^[0-9a-f]{'.$length.'}$/', $value) === 1 && trim($value, '0') !== '' ? $value : null;
    }

    private function nullableString(mixed $value): ?string
    {
        return is_string($value) && $value !== '' ? $value : null;
    }

    private function stack(mixed $trace): ?string
    {
        if (! is_string($trace) || $trace === '') {
            return null;
        }

        return mb_substr($this->redactor->redactString($trace), 0, (int) config('siem.telemetry.max_stack_length', 20000));
    }

    private function occurredAt(mixed $value): Carbon
    {
        if (is_string($value) && $value !== '') {
            try {
                $moment = Carbon::parse($value)->utc();

                // A client clock cannot date an error in the future or years ago.
                if ($moment->lte(now()->addMinutes(5)) && $moment->gte(now()->subDays(7))) {
                    return $moment;
                }
            } catch (Throwable) {
                // an unreadable date: the time of reception is used
            }
        }

        return Carbon::now('UTC');
    }
}
