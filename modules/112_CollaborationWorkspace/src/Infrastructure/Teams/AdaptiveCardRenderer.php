<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Infrastructure\Teams;

use Modules\CollaborationWorkspace\Application\Contracts\CardRenderer;
use Modules\CollaborationWorkspace\Application\Dto\ApprovalCardData;
use Modules\CollaborationWorkspace\Application\Dto\CopilotAnswer;
use Modules\CollaborationWorkspace\Application\Dto\EntityPreview;

/**
 * Microsoft Teams Adaptive Cards, schema version 1.5. The approval card carries an optional comment input and two Action.Submit buttons whose data hold
 * the delivery id (the only thing the callback trusts to find the card; the acting person is identified by the signed activity, never by this data).
 */
final class AdaptiveCardRenderer implements CardRenderer
{
    public const string Schema = 'http://adaptivecards.io/schemas/adaptive-card.json';

    public const string Version = '1.5';

    /**
     * @return array<string, mixed>
     */
    public function approval(ApprovalCardData $data): array
    {
        $body = [
            ['type' => 'TextBlock', 'text' => $data->labels['title'] ?? '', 'weight' => 'Bolder', 'size' => 'Medium', 'wrap' => true],
            ['type' => 'TextBlock', 'text' => trim($data->docTypeLabel.' '.$data->documentNumber), 'weight' => 'Bolder', 'wrap' => true, 'spacing' => 'Small'],
            ['type' => 'FactSet', 'facts' => $this->facts($data)],
        ];

        $actions = [];

        if ($data->isDecided()) {
            $body[] = [
                'type' => 'TextBlock',
                'text' => (string) $data->statusLine,
                'wrap' => true,
                'weight' => 'Bolder',
                'color' => match ($data->outcome) {
                    'approved' => 'Good',
                    'rejected' => 'Attention',
                    default => 'Warning',
                },
                'separator' => true,
            ];
        } else {
            $body[] = [
                'type' => 'Input.Text',
                'id' => 'comment',
                'isMultiline' => true,
                'maxLength' => 1000,
                'label' => $data->labels['comment'] ?? '',
                'placeholder' => $data->labels['comment_placeholder'] ?? '',
            ];
            $actions[] = ['type' => 'Action.Submit', 'title' => $data->labels['approve'] ?? '', 'style' => 'positive', 'data' => ['action' => 'approve', 'delivery_id' => $data->deliveryId]];
            $actions[] = ['type' => 'Action.Submit', 'title' => $data->labels['reject'] ?? '', 'style' => 'destructive', 'data' => ['action' => 'reject', 'delivery_id' => $data->deliveryId]];
        }

        $link = $data->pdfUrl ?? $data->documentUrl;

        if ($link !== null) {
            $actions[] = ['type' => 'Action.OpenUrl', 'title' => $data->labels['open_document'] ?? '', 'url' => $link];
        }

        return $this->card($body, $actions);
    }

    /**
     * @return array<string, mixed>
     */
    public function notice(string $title, string $body, ?string $buttonLabel = null, ?string $buttonUrl = null): array
    {
        $actions = $buttonLabel !== null && $buttonUrl !== null ? [['type' => 'Action.OpenUrl', 'title' => $buttonLabel, 'url' => $buttonUrl]] : [];

        return $this->card([
            ['type' => 'TextBlock', 'text' => $title, 'weight' => 'Bolder', 'size' => 'Medium', 'wrap' => true],
            ['type' => 'TextBlock', 'text' => $body, 'wrap' => true],
        ], $actions);
    }

    /**
     * @return array<string, mixed>
     */
    public function preview(EntityPreview $preview): array
    {
        $facts = [];

        foreach ([['party', $preview->party], ['amount', $preview->amount], ['status', $preview->status]] as [$key, $value]) {
            if ($value !== null && $value !== '') {
                $facts[] = ['title' => $preview->labels[$key] ?? $key, 'value' => $value];
            }
        }

        return $this->card([
            ['type' => 'TextBlock', 'text' => $preview->typeLabel, 'isSubtle' => true, 'size' => 'Small'],
            ['type' => 'TextBlock', 'text' => $preview->title, 'weight' => 'Bolder', 'size' => 'Medium', 'wrap' => true],
            ['type' => 'FactSet', 'facts' => $facts],
        ], [['type' => 'Action.OpenUrl', 'title' => $preview->labels['open'] ?? '', 'url' => $preview->url]]);
    }

    /**
     * @param  array<string, string>  $labels
     * @return array<string, mixed>
     */
    public function copilot(CopilotAnswer $answer, array $labels): array
    {
        $body = [
            ['type' => 'TextBlock', 'text' => $labels['title'] ?? '', 'weight' => 'Bolder', 'wrap' => true],
            ['type' => 'TextBlock', 'text' => $answer->markdown, 'wrap' => true],
        ];

        foreach ($answer->citations as $citation) {
            $body[] = ['type' => 'TextBlock', 'text' => $citation['url'] !== null ? '['.$citation['label'].']('.$citation['url'].')' : $citation['label'], 'wrap' => true, 'isSubtle' => true, 'size' => 'Small', 'spacing' => 'None'];
        }

        $body[] = ['type' => 'TextBlock', 'text' => $labels['footer'] ?? '', 'isSubtle' => true, 'size' => 'Small', 'wrap' => true, 'separator' => true];

        return $this->card($body, []);
    }

    /**
     * @return list<array{title: string, value: string}>
     */
    private function facts(ApprovalCardData $data): array
    {
        $facts = [];

        foreach ([
            [$data->labels['party'] ?? '', $data->partyName],
            [$data->labels['amount'] ?? '', $data->amount],
            [$data->labels['cost_center'] ?? '', $data->costCenter],
            [$data->labels['requested_by'] ?? '', $data->requesterName],
        ] as [$title, $value]) {
            if ($value !== '') {
                $facts[] = ['title' => $title, 'value' => $value];
            }
        }

        return $facts;
    }

    /**
     * @param  list<array<string, mixed>>  $body
     * @param  list<array<string, mixed>>  $actions
     * @return array<string, mixed>
     */
    private function card(array $body, array $actions): array
    {
        $card = ['type' => 'AdaptiveCard', '$schema' => self::Schema, 'version' => self::Version, 'body' => $body];

        if ($actions !== []) {
            $card['actions'] = $actions;
        }

        return $card;
    }
}
