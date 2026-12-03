<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Handlers;

use Modules\PrintDesigner\Application\Commands\SaveAndValidatePrintTemplateCommand;
use Modules\PrintDesigner\Application\Services\PrintTemplateWriter;
use Modules\PrintDesigner\Application\Services\TemplateValidationService;
use Modules\PrintDesigner\Domain\Exceptions\PrintDesignerException;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;

final class SaveAndValidatePrintTemplateHandler
{
    public function __construct(private readonly TemplateValidationService $validation, private readonly PrintTemplateWriter $writer) {}

    /**
     * @throws PrintDesignerException when the layout breaks a rule (422 with the violations) or the template is a read-only system template
     */
    public function handle(SaveAndValidatePrintTemplateCommand $command): PrintDocumentTemplate
    {
        $template = null;

        if ($command->templateId !== null) {
            $template = PrintDocumentTemplate::query()->findOrFail($command->templateId);

            if ($template->tenant_id === null || $template->is_system) {
                throw PrintDesignerException::because('system_template_read_only', [], 403);
            }
        }

        $this->validation->assertCompliant($command->draft);

        return $this->writer->persist($template, $command->draft, $command->userId);
    }
}
