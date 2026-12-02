<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

use Illuminate\Validation\ValidationException;
use Modules\Contracts\Domain\Enums\ClauseCategory;
use Modules\Contracts\Domain\Enums\GoverningLaw;
use Modules\Contracts\Models\ContractClauseTemplate;

final readonly class ManageClauseTemplateHandler
{
    public function handle(ManageClauseTemplateCommand $command): ?ContractClauseTemplate
    {
        if ($command->action === ManageClauseTemplateCommand::ACTION_CREATE) {
            return ContractClauseTemplate::query()->create([
                'tenant_id' => $command->tenantId,
                'code' => (string) $command->code,
                'category' => ClauseCategory::from((string) $command->category),
                'title' => (string) $command->title,
                'title_translations' => $command->titleTranslations,
                'body' => (string) $command->body,
                'body_translations' => $command->bodyTranslations,
                'is_onerous_art_1341' => $command->isOnerousArt1341,
                'governing_law' => GoverningLaw::from($command->governingLaw),
                'version' => 1,
                'is_active' => $command->isActive,
                'sort_order' => $command->sortOrder,
                'created_by' => $command->actorUserId,
            ]);
        }

        $template = ContractClauseTemplate::query()->findOrFail($command->templateId);

        if ($template->tenant_id === null) {
            throw ValidationException::withMessages([
                'template' => __('contracts.clm.global_template_readonly'),
            ]);
        }

        if ($command->action === ManageClauseTemplateCommand::ACTION_DELETE) {
            $template->delete();

            return null;
        }

        $template->update([
            'code' => $command->code ?? $template->code,
            'category' => $command->category !== null ? ClauseCategory::from($command->category) : $template->category,
            'title' => $command->title ?? $template->title,
            'title_translations' => $command->titleTranslations ?? $template->title_translations,
            'body' => $command->body ?? $template->body,
            'body_translations' => $command->bodyTranslations ?? $template->body_translations,
            'is_onerous_art_1341' => $command->isOnerousArt1341,
            'governing_law' => GoverningLaw::from($command->governingLaw),
            'version' => $template->version + 1,
            'is_active' => $command->isActive,
            'sort_order' => $command->sortOrder,
            'updated_by' => $command->actorUserId,
        ]);

        return $template->fresh();
    }
}
