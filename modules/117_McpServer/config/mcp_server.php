<?php

declare(strict_types=1);

use Modules\McpServer\Resources\FiscalSettingsResource;
use Modules\McpServer\Resources\NumberingSeriesResource;
use Modules\McpServer\Resources\TemplatesResource;
use Modules\McpServer\Tools\CreateDraftInvoiceTool;
use Modules\McpServer\Tools\CreateProformaTool;
use Modules\McpServer\Tools\GetCashflowSummaryTool;
use Modules\McpServer\Tools\GetInvoiceDetailsTool;
use Modules\McpServer\Tools\ListUpcomingF24DeadlinesTool;
use Modules\McpServer\Tools\SearchClientsSuppliersTool;
use Modules\McpServer\Tools\SearchInvoicesTool;

return [
    'protocol_version' => '2025-06-18',

    'supported_protocol_versions' => ['2025-06-18', '2025-03-26', '2024-11-05'],

    'server' => [
        'name' => 'fattura-facile',
        'title' => 'FatturaFacile ERP',
        'version' => '1.0.0',
    ],

    'token_prefix' => 'mcp_',

    // Requests per minute and connection (the token) on the JSON-RPC endpoint.
    'rate_limit_per_minute' => (int) env('MCP_RATE_LIMIT_PER_MINUTE', 120),

    'max_search_results' => 50,

    'client_types' => ['claude_desktop', 'claude_code', 'cursor', 'custom'],

    'tools' => [
        SearchInvoicesTool::class,
        GetInvoiceDetailsTool::class,
        CreateDraftInvoiceTool::class,
        CreateProformaTool::class,
        ListUpcomingF24DeadlinesTool::class,
        GetCashflowSummaryTool::class,
        SearchClientsSuppliersTool::class,
    ],

    'resources' => [
        FiscalSettingsResource::class,
        NumberingSeriesResource::class,
        TemplatesResource::class,
    ],
];
