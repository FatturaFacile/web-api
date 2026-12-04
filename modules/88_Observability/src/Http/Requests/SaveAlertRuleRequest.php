<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Validator;
use Modules\Observability\Alerting\WebhookTargetGuard;
use Modules\Observability\Domain\Enums\AlertMetric;
use Modules\Observability\Domain\Enums\AlertSeverity;
use Modules\Observability\Domain\Enums\NotificationChannelType;
use Modules\Observability\Domain\Enums\StatusComponent;

/**
 * Creates or updates an alert rule (latency, error rate, queue, database, connector or health thresholds with severity, window, cooldown and channels).
 */
final class SaveAlertRuleRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'name' => ['required', 'string', 'max:160'],
            'metric' => ['required', Rule::in(AlertMetric::values())],
            'component' => ['nullable', Rule::in(StatusComponent::values())],
            'operator' => ['required', Rule::in(['>', '>=', '<', '<=', '='])],
            'threshold' => ['required', 'numeric', 'min:0', 'max:1000000000'],
            'window_minutes' => ['required', 'integer', 'min:1', 'max:1440'],
            'severity' => ['required', Rule::in(AlertSeverity::values())],
            'cooldown_minutes' => ['required', 'integer', 'min:0', 'max:10080'],
            'consecutive_breaches' => ['sometimes', 'integer', 'min:1', 'max:60'],
            'enabled' => ['sometimes', 'boolean'],
            'runbook_id' => ['nullable', 'uuid', Rule::exists('observability_runbooks', 'id')->whereNull('deleted_at')],
            'tenant_id' => ['nullable', 'uuid', Rule::exists('tenants', 'id')],
            'channels' => ['sometimes', 'array', 'max:10'],
            'channels.*.type' => ['required', Rule::in(NotificationChannelType::values())],
            'channels.*.target' => ['required', 'string', 'max:500'],
        ];
    }

    /**
     * @return array<int, callable(Validator): void>
     */
    public function after(): array
    {
        return [function (Validator $validator): void {
            /** @var list<array{type?: string, target?: string}> $channels */
            $channels = (array) $this->input('channels', []);

            foreach ($channels as $index => $channel) {
                $type = $channel['type'] ?? '';
                $target = (string) ($channel['target'] ?? '');

                if ($type === NotificationChannelType::Email->value && filter_var($target, FILTER_VALIDATE_EMAIL) === false) {
                    $validator->errors()->add("channels.{$index}.target", __('observability.errors.invalid_email'));
                }

                if ($type !== '' && $type !== NotificationChannelType::Email->value && ! WebhookTargetGuard::isAllowed($target)) {
                    $validator->errors()->add("channels.{$index}.target", __('observability.errors.invalid_webhook'));
                }
            }

            $metric = AlertMetric::tryFrom((string) $this->input('metric'));

            if ($metric !== null && $this->filled('tenant_id') && ! $metric->isTenantScopable()) {
                $validator->errors()->add('tenant_id', __('observability.errors.metric_not_tenant_scoped'));
            }
        }];
    }
}
