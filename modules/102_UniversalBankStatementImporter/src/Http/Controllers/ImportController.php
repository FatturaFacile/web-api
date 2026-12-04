<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Gate;
use Modules\Treasury\Models\BankAccount;
use Modules\UniversalBankStatementImporter\Application\DTOs\AnalysisResult;
use Modules\UniversalBankStatementImporter\Application\Queries\ImportQueries;
use Modules\UniversalBankStatementImporter\Application\Services\GridInspector;
use Modules\UniversalBankStatementImporter\Application\Services\StatementAnalyzer;
use Modules\UniversalBankStatementImporter\Application\Services\StatementCommitService;
use Modules\UniversalBankStatementImporter\Domain\Enums\AmountMode;
use Modules\UniversalBankStatementImporter\Domain\Enums\BalanceStatus;
use Modules\UniversalBankStatementImporter\Domain\Enums\BatchStatus;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Enums\LineReconciliationStatus;
use Modules\UniversalBankStatementImporter\Domain\Enums\MatchField;
use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;
use Modules\UniversalBankStatementImporter\Domain\Enums\ProviderType;
use Modules\UniversalBankStatementImporter\Domain\Enums\RuleActionType;
use Modules\UniversalBankStatementImporter\Domain\Support\SafeRegex;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserConfig;
use Modules\UniversalBankStatementImporter\Http\Controllers\Concerns\InteractsWithBankImport;
use Modules\UniversalBankStatementImporter\Http\Presenters\ImportPreviewPresenter;
use Modules\UniversalBankStatementImporter\Http\Requests\ImportStatementRequest;
use Modules\UniversalBankStatementImporter\Http\Requests\InspectStatementRequest;
use Modules\UniversalBankStatementImporter\Http\Resources\BatchResource;
use Modules\UniversalBankStatementImporter\Models\BankImportProfile;
use Modules\UniversalBankStatementImporter\Models\BankStatementImportBatch;
use OpenApi\Attributes as OA;

/**
 * Universal bank statement import (Mod 210): the options of the screens, the raw rows for the column mapper, the preview of a file and its commit.
 */
final class ImportController extends Controller
{
    use ApiResponse;
    use InteractsWithBankImport;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/treasury/bank-statements/meta', operationId: 'bankStatementImportMeta', summary: 'Options of the import screens: formats, enumerations, date and number formats, limits', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Options')])]
    public function meta(): JsonResponse
    {
        Gate::authorize('viewAny', BankImportProfile::class);

        return $this->successResponse([
            'file_formats' => FileFormat::values(),
            'provider_types' => ProviderType::values(),
            'amount_modes' => AmountMode::values(),
            'match_fields' => MatchField::values(),
            'action_types' => RuleActionType::values(),
            'posting_modes' => PostingMode::values(),
            'reconciliation_statuses' => LineReconciliationStatus::values(),
            'batch_statuses' => BatchStatus::values(),
            'balance_statuses' => BalanceStatus::values(),
            'statement_fields' => ParserConfig::FIELDS,
            'encodings' => ParserConfig::ENCODINGS,
            'delimiters' => ParserConfig::DELIMITERS,
            'date_formats' => ['auto', 'dd.MM.yyyy', 'dd/MM/yyyy', 'MM/dd/yyyy', 'yyyy-MM-dd', 'dd-MM-yyyy', 'yyyyMMdd', 'dd-MMM-yyyy', 'yyyy-MM-dd HH:mm:ss', 'iso', 'excel_serial'],
            'number_formats' => [
                ['id' => 'swiss', 'decimal_separator' => '.', 'thousands_separator' => "'"],
                ['id' => 'european', 'decimal_separator' => ',', 'thousands_separator' => '.'],
                ['id' => 'us', 'decimal_separator' => '.', 'thousands_separator' => ','],
                ['id' => 'plain_comma', 'decimal_separator' => ',', 'thousands_separator' => null],
                ['id' => 'plain_dot', 'decimal_separator' => '.', 'thousands_separator' => null],
            ],
            'extensions' => ['mt940', 'sta', '940', 'swi', 'mt942', 'bai', 'bai2', 'ofx', 'qfx', 'qif', 'csv', 'tsv', 'txt', 'xlsx', 'xls', 'ods'],
            'max_file_kb' => 20480,
            'regex' => ['max_pattern_length' => SafeRegex::MAX_PATTERN_LENGTH, 'flags' => 'iu', 'max_samples' => 500],
        ], $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/treasury/bank-statements/inspect', operationId: 'bankStatementImportInspect', summary: 'Raw rows of a CSV or spreadsheet with the detected delimiter and encoding and a proposed column mapping', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Sample rows')])]
    public function inspect(InspectStatementRequest $request, GridInspector $inspector): JsonResponse
    {
        Gate::authorize('viewAny', BankImportProfile::class);

        [$content, $name] = $this->upload($request->file('file'));

        return $this->successResponse($inspector->inspect($content, $name, $request->parserConfig()), $this->message('inspected'));
    }

    #[OA\Post(path: '/api/v1/treasury/bank-statements/preview', operationId: 'bankStatementImportPreview', summary: 'Reads a statement file: lines, duplicates, rule results (dry run), balance check. Nothing is stored', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Preview'), new OA\Response(response: 422, description: 'Unreadable file or invalid settings')])]
    public function preview(ImportStatementRequest $request, StatementAnalyzer $analyzer, ImportPreviewPresenter $presenter, ImportQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', BankImportProfile::class);

        $account = $queries->account((string) $request->input('bank_account_id'));
        $analysis = $this->analyze($request, $analyzer, $account, $queries->profile($request->input('profile_id')));

        return $this->successResponse($presenter->present($analysis), $this->message('previewed'));
    }

    #[OA\Post(path: '/api/v1/treasury/bank-statements/commit', operationId: 'bankStatementImportCommit', summary: 'Stores the batch and its new lines, books the direct ledger postings and sends the rest to the bank reconciliation engine (Mod 012)', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 201, description: 'Batch'), new OA\Response(response: 422, description: 'Refused (balance mismatch, nothing new, account mismatch)')])]
    public function commit(ImportStatementRequest $request, StatementAnalyzer $analyzer, StatementCommitService $commit, ImportQueries $queries): JsonResponse
    {
        Gate::authorize('create', BankStatementImportBatch::class);

        $account = $queries->account((string) $request->input('bank_account_id'));
        $profile = $queries->profile($request->input('profile_id'));
        $analysis = $this->analyze($request, $analyzer, $account, $profile);
        $batch = $commit->commit(
            $analysis,
            $account,
            $profile,
            $this->userId(),
            $request->boolean('allow_balance_discrepancy'),
            $request->boolean('allow_account_mismatch'),
        );

        return $this->createdResponse(new BatchResource($batch->load(['bankAccount', 'profile'])), $this->message('imported'));
    }

    private function analyze(ImportStatementRequest $request, StatementAnalyzer $analyzer, BankAccount $account, ?BankImportProfile $profile): AnalysisResult
    {
        [$content, $name] = $this->upload($request->file('file'));

        return $analyzer->analyze($content, $name, $account, $profile, $request->parserConfig(), $request->formatHint(), $request->overridesByLine(), $request->tolerance());
    }

    /**
     * @return array{0: string, 1: string} the content and the client file name
     */
    private function upload(?UploadedFile $file): array
    {
        abort_if($file === null, 422);

        return [(string) file_get_contents($file->getRealPath()), $file->getClientOriginalName()];
    }
}
