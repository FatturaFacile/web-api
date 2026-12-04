<?php

declare(strict_types=1);

namespace Modules\McpServer\Resources;

use Modules\Communication\Models\CommunicationTemplate;
use Modules\McpServer\Contracts\McpResource;
use Modules\McpServer\Protocol\McpContext;

final class TemplatesResource implements McpResource
{
    public function uri(): string
    {
        return 'fatturafacile://templates';
    }

    public function name(): string
    {
        return 'Email and letter templates';
    }

    public function description(): string
    {
        return 'Active communication templates of the company (code, channel, locale, subject and body with placeholders).';
    }

    public function read(McpContext $context): array
    {
        $templates = CommunicationTemplate::query()->where('is_active', true)->orderBy('code')->orderBy('locale')->limit(200)->get();

        return [
            'templates' => $templates->map(fn (CommunicationTemplate $template): array => [
                'code' => $template->code,
                'channel' => $template->channel,
                'locale' => $template->locale,
                'subject' => $template->subject,
                'body' => $template->body,
            ])->all(),
        ];
    }
}
