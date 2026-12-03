<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use Modules\OmnichannelMessaging\Application\Support\ResolvedEntity;
use Modules\OmnichannelMessaging\Models\ApprovedMessageTemplate;

/**
 * Fills the {{1}}, {{2}} placeholders of a template body. Values come from the request first, then from the ERP record through the source named in
 * the placeholder schema of the template.
 */
final class TemplateRenderer
{
    /**
     * Placeholder numbers used by a body, ascending and unique.
     *
     * @return list<int>
     */
    public function placeholders(string $body): array
    {
        preg_match_all('/\{\{\s*(\d+)\s*\}\}/', $body, $matches);
        $numbers = array_values(array_unique(array_map('intval', $matches[1])));
        sort($numbers);

        return $numbers;
    }

    /**
     * @param  array<int|string, mixed>  $variables  placeholder number => text
     */
    public function render(string $body, array $variables): string
    {
        return (string) preg_replace_callback('/\{\{\s*(\d+)\s*\}\}/', static fn (array $match): string => (string) ($variables[$match[1]] ?? $variables[(int) $match[1]] ?? ''), $body);
    }

    /**
     * Values for every placeholder of the template: explicit variables win, the rest comes from the ERP record.
     *
     * @param  array<int|string, mixed>  $explicit
     * @return array<int, string>
     */
    public function resolveValues(ApprovedMessageTemplate $template, ?ResolvedEntity $entity, array $explicit = [], ?string $paymentLink = null): array
    {
        $schema = [];

        foreach ((array) $template->body_placeholders_schema as $item) {
            $schema[$item['index']] = (string) ($item['source'] ?? '');
        }

        $values = [];

        foreach ($this->placeholders($template->body_text) as $number) {
            $given = $explicit[(string) $number] ?? $explicit[$number] ?? null;
            $source = $schema[$number] ?? '';
            $fromEntity = match (true) {
                $source === 'entity.payment_link' => (string) $paymentLink,
                str_starts_with($source, 'literal:') => substr($source, 8),
                default => $entity === null ? '' : $entity->value($source),
            };

            $values[$number] = is_scalar($given) && trim((string) $given) !== '' ? trim((string) $given) : $fromEntity;
        }

        return $values;
    }

    /**
     * Numbers of the placeholders that still have no value.
     *
     * @param  array<int, string>  $values
     * @return list<int>
     */
    public function missing(ApprovedMessageTemplate $template, array $values): array
    {
        return array_values(array_filter($this->placeholders($template->body_text), static fn (int $number): bool => trim($values[$number] ?? '') === ''));
    }

    /**
     * Ordered body parameters of the provider call.
     *
     * @param  array<int, string>  $values
     * @return list<string>
     */
    public function parameters(ApprovedMessageTemplate $template, array $values): array
    {
        return array_map(static fn (int $number): string => $values[$number] ?? '', $this->placeholders($template->body_text));
    }
}
