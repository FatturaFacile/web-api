<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Infrastructure\Slack;

use Modules\CollaborationWorkspace\Application\Contracts\CardRenderer;
use Modules\CollaborationWorkspace\Application\Dto\ApprovalCardData;
use Modules\CollaborationWorkspace\Application\Dto\CopilotAnswer;
use Modules\CollaborationWorkspace\Application\Dto\EntityPreview;
use Modules\CollaborationWorkspace\Application\Services\MarkdownToSlack;

/**
 * Slack Block Kit payloads. The approval message holds an optional comment input and the Approve / Reject buttons, whose value is the delivery id.
 * Every payload has the plain "text" fallback Slack shows in notifications.
 */
final class BlockKitRenderer implements CardRenderer
{
    public const string ApproveActionId = 'approval_approve';

    public const string RejectActionId = 'approval_reject';

    public const string CommentBlockId = 'approval_comment_block';

    public const string CommentActionId = 'approval_comment';

    public function __construct(private readonly MarkdownToSlack $markdown) {}

    /**
     * @return array<string, mixed>
     */
    public function approval(ApprovalCardData $data): array
    {
        $title = trim($data->docTypeLabel.' '.$data->documentNumber);
        $blocks = [
            ['type' => 'header', 'text' => ['type' => 'plain_text', 'text' => $this->clip($data->labels['title'] ?? '', 150), 'emoji' => true]],
            ['type' => 'section', 'text' => ['type' => 'mrkdwn', 'text' => '*'.$this->escape($title).'*']],
            ['type' => 'section', 'fields' => $this->fields($data)],
        ];

        if ($data->isDecided()) {
            $icon = match ($data->outcome) {
                'approved' => ':white_check_mark: ',
                'rejected' => ':x: ',
                default => ':information_source: ',
            };
            $blocks[] = ['type' => 'context', 'elements' => [['type' => 'mrkdwn', 'text' => $icon.$this->escape((string) $data->statusLine)]]];
        } else {
            $blocks[] = [
                'type' => 'input',
                'block_id' => self::CommentBlockId,
                'optional' => true,
                'label' => ['type' => 'plain_text', 'text' => $this->clip($data->labels['comment'] ?? '', 2000)],
                'element' => [
                    'type' => 'plain_text_input',
                    'action_id' => self::CommentActionId,
                    'multiline' => true,
                    'max_length' => 1000,
                    'placeholder' => ['type' => 'plain_text', 'text' => $this->clip($data->labels['comment_placeholder'] ?? '', 150)],
                ],
            ];

            $elements = [
                ['type' => 'button', 'action_id' => self::ApproveActionId, 'style' => 'primary', 'value' => $data->deliveryId, 'text' => ['type' => 'plain_text', 'text' => $data->labels['approve'] ?? '', 'emoji' => true]],
                ['type' => 'button', 'action_id' => self::RejectActionId, 'style' => 'danger', 'value' => $data->deliveryId, 'text' => ['type' => 'plain_text', 'text' => $data->labels['reject'] ?? '', 'emoji' => true]],
            ];

            $link = $data->pdfUrl ?? $data->documentUrl;

            if ($link !== null) {
                $elements[] = ['type' => 'button', 'action_id' => 'approval_open_document', 'url' => $link, 'text' => ['type' => 'plain_text', 'text' => $data->labels['open_document'] ?? '', 'emoji' => true]];
            }

            $blocks[] = ['type' => 'actions', 'block_id' => 'approval_actions', 'elements' => $elements];
        }

        return ['text' => trim(($data->labels['title'] ?? '').': '.$title.($data->isDecided() ? ' — '.$data->statusLine : '')), 'blocks' => $blocks];
    }

    /**
     * @return array<string, mixed>
     */
    public function notice(string $title, string $body, ?string $buttonLabel = null, ?string $buttonUrl = null): array
    {
        $blocks = [
            ['type' => 'section', 'text' => ['type' => 'mrkdwn', 'text' => '*'.$this->escape($title)."*\n".$this->escape($body)]],
        ];

        if ($buttonLabel !== null && $buttonUrl !== null) {
            $blocks[] = ['type' => 'actions', 'elements' => [['type' => 'button', 'action_id' => 'notice_open', 'url' => $buttonUrl, 'text' => ['type' => 'plain_text', 'text' => $buttonLabel]]]];
        }

        return ['text' => $title.': '.$body, 'blocks' => $blocks];
    }

    /**
     * @return array<string, mixed>
     */
    public function preview(EntityPreview $preview): array
    {
        $fields = [];

        foreach ([['party', $preview->party], ['amount', $preview->amount], ['status', $preview->status]] as [$key, $value]) {
            if ($value !== null && $value !== '') {
                $fields[] = ['type' => 'mrkdwn', 'text' => '*'.$this->escape($preview->labels[$key] ?? $key).":*\n".$this->escape($value)];
            }
        }

        $blocks = [
            ['type' => 'context', 'elements' => [['type' => 'mrkdwn', 'text' => $this->escape($preview->typeLabel)]]],
            ['type' => 'section', 'text' => ['type' => 'mrkdwn', 'text' => '*'.$this->escape($preview->title).'*']],
        ];

        if ($fields !== []) {
            $blocks[] = ['type' => 'section', 'fields' => $fields];
        }

        $blocks[] = ['type' => 'actions', 'elements' => [['type' => 'button', 'action_id' => 'preview_open', 'url' => $preview->url, 'text' => ['type' => 'plain_text', 'text' => $preview->labels['open'] ?? '']]]];

        return ['text' => $preview->typeLabel.': '.$preview->title, 'blocks' => $blocks];
    }

    /**
     * @param  array<string, string>  $labels
     * @return array<string, mixed>
     */
    public function copilot(CopilotAnswer $answer, array $labels): array
    {
        $blocks = [
            ['type' => 'section', 'text' => ['type' => 'mrkdwn', 'text' => $this->clip($this->markdown->convert($answer->markdown), 2900)]],
        ];

        if ($answer->citations !== []) {
            $sources = array_map(fn (array $citation): string => $citation['url'] !== null ? '<'.$citation['url'].'|'.$this->escape($citation['label']).'>' : $this->escape($citation['label']), $answer->citations);
            $blocks[] = ['type' => 'context', 'elements' => [['type' => 'mrkdwn', 'text' => $this->clip(implode(' · ', $sources), 2900)]]];
        }

        $blocks[] = ['type' => 'context', 'elements' => [['type' => 'mrkdwn', 'text' => $this->escape($labels['footer'] ?? '')]]];

        return ['text' => $this->clip($answer->markdown, 3000), 'blocks' => $blocks];
    }

    /**
     * @return list<array{type: string, text: string}>
     */
    private function fields(ApprovalCardData $data): array
    {
        $fields = [];

        foreach ([
            [$data->labels['party'] ?? '', $data->partyName],
            [$data->labels['amount'] ?? '', $data->amount],
            [$data->labels['cost_center'] ?? '', $data->costCenter],
            [$data->labels['requested_by'] ?? '', $data->requesterName],
        ] as [$label, $value]) {
            if ($value !== '') {
                $fields[] = ['type' => 'mrkdwn', 'text' => '*'.$this->escape($label).":*\n".$this->escape($value)];
            }
        }

        return $fields === [] ? [['type' => 'mrkdwn', 'text' => ' ']] : $fields;
    }

    /**
     * Slack control characters of a text that is not meant as markup.
     */
    private function escape(string $text): string
    {
        return str_replace(['&', '<', '>'], ['&amp;', '&lt;', '&gt;'], $text);
    }

    private function clip(string $text, int $limit): string
    {
        return mb_strlen($text) > $limit ? mb_substr($text, 0, $limit - 1).'…' : $text;
    }
}
