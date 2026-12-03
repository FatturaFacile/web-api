<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Contracts;

use Modules\CollaborationWorkspace\Application\Dto\ApprovalCardData;
use Modules\CollaborationWorkspace\Application\Dto\CopilotAnswer;
use Modules\CollaborationWorkspace\Application\Dto\EntityPreview;

/**
 * Turns the facts of a card or message into the payload of a platform: a Microsoft Teams Adaptive Card (schema 1.5) or the blocks of a Slack Block Kit message.
 */
interface CardRenderer
{
    /**
     * The approval card, with comment field and buttons while undecided, with the status line once decided.
     *
     * @return array<string, mixed>
     */
    public function approval(ApprovalCardData $data): array;

    /**
     * A short notice: a title, a text and an optional link button.
     *
     * @return array<string, mixed>
     */
    public function notice(string $title, string $body, ?string $buttonLabel = null, ?string $buttonUrl = null): array;

    /**
     * The preview of an ERP record.
     *
     * @return array<string, mixed>
     */
    public function preview(EntityPreview $preview): array;

    /**
     * The answer of the Copilot with its sources and footer.
     *
     * @param  array<string, string>  $labels  localised captions: title, footer
     * @return array<string, mixed>
     */
    public function copilot(CopilotAnswer $answer, array $labels): array;
}
