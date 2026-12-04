<?php

declare(strict_types=1);

namespace Modules\McpServer\Tools;

final class CreateProformaTool extends AbstractCreateDocumentTool
{
    public function name(): string
    {
        return 'create_proforma';
    }

    public function title(): string
    {
        return 'Create proforma';
    }

    public function description(): string
    {
        return 'Creates a proforma (pre-invoice) for a client. A proforma has no fiscal value and is never sent to SDI.';
    }

    protected function documentType(): string
    {
        return 'proforma';
    }
}
