<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\PortalChatbotKnowledgeData;
use Modules\ConversationalPortalAiBot\Infrastructure\Knowledge\LexicalKnowledgeRetriever;
use Modules\ConversationalPortalAiBot\Models\ChatbotKnowledgeChunk;

/**
 * Global reference data of the portal chatbot (Mod 307): the starter FAQs of the self-service portal in Italian, English, German and French. The rows have no
 * company (visible to all, read-only) and are replaced by source and language, so the seeder is idempotent. The interface labels live in the frontend
 * translation seeder (PortalChatbotFrontendTranslations), the texts the bot writes in `lang/{it,de,fr,en}/portal_chatbot.php`.
 */
final class PortalChatbotReferenceSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        foreach (PortalChatbotKnowledgeData::faqs() as $code => $faq) {
            foreach ($faq['texts'] as $locale => $text) {
                ChatbotKnowledgeChunk::query()->withTrashed()->updateOrCreate(
                    ['tenant_id' => null, 'source_type' => 'faq', 'source_id' => $code, 'locale' => $locale],
                    [
                        'source_title' => $text['title'],
                        'section_ref' => $faq['section'],
                        'page_ref' => null,
                        'content' => $text['content'],
                        'content_normalized' => LexicalKnowledgeRetriever::normalize($text['content']),
                        'content_hash' => hash('sha256', $text['content']),
                        'is_active' => true,
                        'deleted_at' => null,
                    ],
                );
            }
        }
    }
}
