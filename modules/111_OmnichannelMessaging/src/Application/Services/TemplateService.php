<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use Modules\OmnichannelMessaging\Domain\Enums\ApprovalStatus;
use Modules\OmnichannelMessaging\Models\ApprovedMessageTemplate;

/**
 * Creates, changes, removes and previews message templates. A template that is edited after approval goes back to "draft": the provider has to
 * approve the new text again.
 */
final class TemplateService
{
    public function __construct(private readonly TemplateRenderer $renderer) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): ApprovedMessageTemplate
    {
        $template = new ApprovedMessageTemplate($this->attributes($data));
        $template->approval_status ??= ApprovalStatus::Draft;
        $template->created_by = $userId;
        $template->updated_by = $userId;
        $template->save();

        return $template->load('account');
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(ApprovedMessageTemplate $template, array $data, ?string $userId): ApprovedMessageTemplate
    {
        $template->fill($this->attributes($data));

        $textChanged = $template->isDirty(['body_text', 'header_media_type', 'interactive_buttons', 'locale_code']);

        if ($textChanged && ! array_key_exists('approval_status', $data) && $template->approval_status === ApprovalStatus::Approved) {
            $template->approval_status = ApprovalStatus::Draft;
        }

        $template->updated_by = $userId;
        $template->save();

        return $template->load('account');
    }

    public function delete(ApprovedMessageTemplate $template): void
    {
        $template->delete();
    }

    /**
     * Renders a body for the live preview; placeholders without a value stay visible as {{n}}.
     *
     * @param  array<int|string, mixed>  $variables
     * @param  list<array<string, mixed>>  $buttons
     * @return array{rendered_body: string, buttons: list<array<string, mixed>>}
     */
    public function preview(string $body, array $variables, array $buttons): array
    {
        $values = [];

        foreach ($this->renderer->placeholders($body) as $number) {
            $given = $variables[(string) $number] ?? $variables[$number] ?? null;
            $values[(string) $number] = is_scalar($given) && trim((string) $given) !== '' ? (string) $given : '{{'.$number.'}}';
        }

        return [
            'rendered_body' => $this->renderer->render($body, $values),
            'buttons' => array_map(static fn (array $button): array => [
                'id' => (string) ($button['id'] ?? ''),
                'type' => (string) ($button['type'] ?? 'quick_reply'),
                'label' => (string) ($button['label'] ?? ''),
                'url' => isset($button['url']) ? (string) $button['url'] : null,
            ], $buttons),
        ];
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        return array_intersect_key($data, array_flip([
            'account_id', 'template_code', 'external_template_name', 'category', 'locale_code', 'header_media_type', 'body_text',
            'body_placeholders_schema', 'interactive_buttons', 'approval_status', 'is_active',
        ]));
    }
}
