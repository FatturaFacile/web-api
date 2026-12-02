<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Support;

/**
 * Cleans a user message before it is stored for display or handed to the model: no markup, no control or zero-width characters, collapsed white space.
 */
final class MessageSanitizer
{
    public function sanitize(string $text, int $maxLength): string
    {
        $text = mb_substr($text, 0, $maxLength);
        $text = strip_tags($text);
        $text = (string) preg_replace('/[\x{200B}-\x{200F}\x{2060}\x{FEFF}\x00-\x08\x0B\x0C\x0E-\x1F\x7F]/u', '', $text);
        $text = (string) preg_replace('/[ \t]+/u', ' ', $text);
        $text = (string) preg_replace('/\n{3,}/u', "\n\n", $text);

        return trim($text);
    }
}
