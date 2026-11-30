<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\CertifiedMailReplyTemplateData;
use Modules\CertifiedMailNlpGateway\Application\Services\TemplateService;
use Modules\CertifiedMailNlpGateway\Models\CertifiedReplyTemplate;

/**
 * Global reference data of the certified mail gateway (Mod 306): the pre-approved reply templates per jurisdiction (IT, CH) and language (it, en, de, fr;
 * the Italian text serves it-IT and it-CH). The rows have no company (visible to all, read-only) and are replaced by code and language, so the seeder is
 * idempotent. The interface labels live in the frontend translation seeder (CertifiedMailFrontendTranslations).
 */
final class CertifiedMailReferenceSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        foreach (CertifiedMailReplyTemplateData::templates() as $code => $template) {
            foreach ($template['texts'] as $locale => $text) {
                CertifiedReplyTemplate::query()->withTrashed()->updateOrCreate(
                    ['tenant_id' => null, 'code' => $code, 'locale' => $locale],
                    [
                        'jurisdiction' => $template['jurisdiction'],
                        'name' => $text['name'],
                        'subject_template' => $text['subject'],
                        'body_template' => $text['body'],
                        'applicable_categories' => $template['categories'],
                        'variables' => TemplateService::VARIABLES,
                        'is_active' => true,
                        'is_system' => true,
                        'deleted_at' => null,
                    ],
                );
            }
        }
    }
}
