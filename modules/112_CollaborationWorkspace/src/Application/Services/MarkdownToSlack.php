<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

/**
 * The few Markdown constructs the Copilot writes, in the "mrkdwn" dialect of Slack: headings and **bold** become *bold*, [text](url) becomes <url|text>,
 * list dashes become bullets. Slack control characters of the text are escaped first.
 */
final class MarkdownToSlack
{
    public function convert(string $markdown): string
    {
        $text = str_replace(['&', '<', '>'], ['&amp;', '&lt;', '&gt;'], $markdown);
        $text = (string) preg_replace('/^#{1,6}\s+(.+)$/m', '*$1*', $text);
        $text = (string) preg_replace('/\*\*(.+?)\*\*/s', '*$1*', $text);
        $text = (string) preg_replace('/\[([^\]]+)\]\((https?:\/\/[^)\s]+)\)/', '<$2|$1>', $text);

        return (string) preg_replace('/^\s*[-*]\s+/m', '• ', $text);
    }
}
