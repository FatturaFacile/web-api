<?php

declare(strict_types=1);

namespace Modules\McpServer\Tools;

final class CreateDraftInvoiceTool extends AbstractCreateDocumentTool
{
    public function name(): string
    {
        return 'create_draft_invoice';
    }

    public function title(): string
    {
        return 'Create draft invoice';
    }

    public function description(): string
    {
        return 'Creates a sales invoice as a DRAFT for a client. It is not numbered, not posted and never sent to SDI: a person must review and issue it in the application.';
    }

    protected function documentType(): string
    {
        return 'standard';
    }
}
