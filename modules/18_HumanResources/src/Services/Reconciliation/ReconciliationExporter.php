<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\Reconciliation;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use DOMDocument;
use DOMElement;
use InvalidArgumentException;
use Modules\HumanResources\Models\PayrollReconciliation;
use Modules\HumanResources\Services\Exports\ItalyLulExportService;
use Modules\Payroll\Swissdec\SwissdecElmXmlSerializer;

/**
 * The exports of a locked payroll month, built from the snapshot stored at lock time so that they always show what was
 * reconciled: `lul_csv` (the existing Libro Unico del Lavoro extract, one block of daily rows per employee), `lul_json`,
 * `lul_xml` (company schema LulAttendance.xsd) and `swissdec_elm` (ELM-ready structure, not certified). The LUL formats
 * default to the employees of Italian jurisdiction and the Swissdec format to those of Swiss jurisdiction.
 */
final class ReconciliationExporter
{
    public const string LulCsv = 'lul_csv';

    public const string LulJson = 'lul_json';

    public const string LulXml = 'lul_xml';

    public const string SwissdecElm = 'swissdec_elm';

    public const array Formats = [self::LulCsv, self::LulJson, self::LulXml, self::SwissdecElm];

    public const string XmlNamespace = 'urn:fatturafacile:hr:lul-attendance:1.0';

    private const array Figures = [
        'Worked' => 'worked', 'Ordinary' => 'ordinary', 'Overtime' => 'overtime', 'Night' => 'night', 'SundayHoliday' => 'sunday_holiday',
        'PaidLeave' => 'paid_leave', 'UnpaidLeave' => 'unpaid_leave', 'Sick' => 'sick', 'Accident' => 'accident', 'Credited' => 'credited',
        'Payable' => 'payable', 'Target' => 'target', 'FteTarget' => 'fte_target', 'Balance' => 'balance',
    ];

    public function __construct(
        private readonly ItalyLulExportService $lul,
        private readonly SwissdecAttendanceDeclarationBuilder $swissdec,
        private readonly SwissdecElmXmlSerializer $serializer,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @param  'CH'|'IT'|'all'|null  $jurisdiction  null selects the default of the format
     * @return array{content: string, filename: string, mime: string, certified: bool}
     */
    public function export(PayrollReconciliation $snapshot, string $format, ?string $jurisdiction = null): array
    {
        $period = sprintf('%04d-%02d', $snapshot->year, $snapshot->month);
        $employees = $this->employees($snapshot, $jurisdiction ?? ($format === self::SwissdecElm ? 'CH' : 'IT'));

        return match ($format) {
            self::LulCsv => ['content' => $this->csv($snapshot, $employees), 'filename' => "lul_attendance_{$period}.csv", 'mime' => 'text/csv; charset=UTF-8', 'certified' => false],
            self::LulJson => ['content' => $this->json($snapshot, $employees), 'filename' => "lul_attendance_{$period}.json", 'mime' => 'application/json', 'certified' => false],
            self::LulXml => ['content' => $this->xml($snapshot, $employees), 'filename' => "lul_attendance_{$period}.xml", 'mime' => 'application/xml', 'certified' => false],
            self::SwissdecElm => ['content' => $this->elm($snapshot, $employees), 'filename' => "swissdec_elm_attendance_{$period}.xml", 'mime' => 'application/xml', 'certified' => false],
            default => throw new InvalidArgumentException(__('hr_reconciliation.unsupported_format')),
        };
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function employees(PayrollReconciliation $snapshot, string $jurisdiction): array
    {
        return array_values(array_filter(
            (array) $snapshot->employees,
            static fn (array $row): bool => $jurisdiction === 'all' || $row['jurisdiction'] === $jurisdiction,
        ));
    }

    /**
     * The daily rows of the existing LUL extract, one block per employee linked to a user, under a single header.
     *
     * @param  list<array<string, mixed>>  $employees
     */
    private function csv(PayrollReconciliation $snapshot, array $employees): string
    {
        $from = sprintf('%04d-%02d-01', $snapshot->year, $snapshot->month);
        $to = date('Y-m-t', (int) strtotime($from));
        $users = User::query()->whereIn('id', array_filter(array_column($employees, 'user_id')))->get()->keyBy('id');
        $header = null;
        $lines = [];

        foreach ($employees as $row) {
            $user = $row['user_id'] === null ? null : $users->get($row['user_id']);

            if ($user === null) {
                continue;
            }

            $rows = preg_split('/\r\n|\n/', trim($this->lul->exportCsv($user, $from, $to)['content'])) ?: [];

            if ($rows === [] || $rows[0] === '') {
                continue;
            }

            $header ??= array_shift($rows);

            if ($rows !== [] && $rows[0] === $header) {
                array_shift($rows);
            }

            array_push($lines, ...$rows);
        }

        return $header === null ? '' : implode("\r\n", [$header, ...$lines])."\r\n";
    }

    /**
     * @param  list<array<string, mixed>>  $employees
     */
    private function json(PayrollReconciliation $snapshot, array $employees): string
    {
        $document = [
            'schema' => 'fatturafacile.hr.lul-attendance',
            'version' => '1.0',
            'period' => $this->period($snapshot),
            'company' => ['name' => $this->companyName()],
            'reconciliation' => $this->reconciliation($snapshot),
            'employees' => array_map(static fn (array $row): array => [
                'employee_id' => $row['employee_id'],
                'employee_number' => $row['employee_number'],
                'full_name' => $row['full_name'],
                'jurisdiction' => $row['jurisdiction'],
                'fte_ratio' => $row['fte_ratio'],
                'payable_hours' => $row['breakdown'],
            ], $employees),
            'totals' => $this->totals($employees),
        ];

        return (string) json_encode($document, JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_PRESERVE_ZERO_FRACTION);
    }

    /**
     * @param  list<array<string, mixed>>  $employees
     */
    private function xml(PayrollReconciliation $snapshot, array $employees): string
    {
        $dom = new DOMDocument('1.0', 'UTF-8');
        $dom->formatOutput = true;
        $root = $dom->createElementNS(self::XmlNamespace, 'LulAttendance');
        $root->setAttribute('version', '1.0');
        $dom->appendChild($root);

        $period = $this->period($snapshot);
        $periodNode = $this->node($dom, $root, 'Period');
        foreach (['year', 'month', 'from', 'to'] as $attribute) {
            $periodNode->setAttribute($attribute, (string) $period[$attribute]);
        }

        $this->text($dom, $this->node($dom, $root, 'Company'), 'Name', $this->companyName());

        $reconciliation = $this->reconciliation($snapshot);
        $reconciliationNode = $this->node($dom, $root, 'Reconciliation');
        $reconciliationNode->setAttribute('lockedAt', (string) $reconciliation['locked_at']);
        $reconciliationNode->setAttribute('blockingAnomalies', (string) $reconciliation['blocking_anomalies']);
        $reconciliationNode->setAttribute('warningAnomalies', (string) $reconciliation['warning_anomalies']);
        $reconciliationNode->setAttribute('overridden', $reconciliation['overridden'] ? 'true' : 'false');

        $employeesNode = $this->node($dom, $root, 'Employees');

        foreach ($employees as $row) {
            $node = $this->node($dom, $employeesNode, 'Employee');
            $node->setAttribute('id', (string) $row['employee_id']);
            $node->setAttribute('number', (string) $row['employee_number']);
            $node->setAttribute('jurisdiction', (string) $row['jurisdiction']);
            $this->text($dom, $node, 'FullName', (string) $row['full_name']);
            $this->text($dom, $node, 'FteRatio', (string) $row['fte_ratio']);
            $this->figures($dom, $this->node($dom, $node, 'PayableHours'), (array) $row['breakdown']);
        }

        $this->figures($dom, $this->node($dom, $root, 'Totals'), $this->totals($employees));

        return (string) $dom->saveXML();
    }

    /**
     * @param  list<array<string, mixed>>  $employees
     */
    private function elm(PayrollReconciliation $snapshot, array $employees): string
    {
        $tenant = Tenant::query()->findOrFail($this->tenantContext->getTenantId());

        return $this->serializer->toXml($this->swissdec->build($tenant, $snapshot, $employees));
    }

    /**
     * @param  array<string, mixed>  $breakdown
     */
    private function figures(DOMDocument $dom, DOMElement $parent, array $breakdown): void
    {
        foreach (self::Figures as $element => $key) {
            $node = $this->text($dom, $parent, $element, (string) $breakdown[$key.'_hours']);
            $node->setAttribute('minutes', (string) $breakdown[$key.'_minutes']);
        }

        $tiers = (array) ($breakdown['overtime_tiers'] ?? []);

        if ($tiers === []) {
            return;
        }

        $tiersNode = $this->node($dom, $parent, 'OvertimeTiers');

        foreach ($tiers as $tier) {
            $node = $this->text($dom, $tiersNode, 'Tier', PayableHours::hours((int) $tier['minutes']));
            $node->setAttribute('minutes', (string) $tier['minutes']);

            foreach (['ruleCode' => 'rule_code', 'wageTypeCode' => 'wage_type_code', 'premiumPercent' => 'premium_percent'] as $attribute => $key) {
                if (isset($tier[$key]) && $tier[$key] !== '') {
                    $node->setAttribute($attribute, (string) $tier[$key]);
                }
            }
        }
    }

    private function node(DOMDocument $dom, DOMElement $parent, string $name): DOMElement
    {
        $node = $dom->createElementNS(self::XmlNamespace, $name);
        $parent->appendChild($node);

        return $node;
    }

    private function text(DOMDocument $dom, DOMElement $parent, string $name, string $value): DOMElement
    {
        $node = $this->node($dom, $parent, $name);
        $node->appendChild($dom->createTextNode($value));

        return $node;
    }

    /**
     * @return array{year: int, month: int, from: string, to: string}
     */
    private function period(PayrollReconciliation $snapshot): array
    {
        $from = sprintf('%04d-%02d-01', $snapshot->year, $snapshot->month);

        return ['year' => $snapshot->year, 'month' => $snapshot->month, 'from' => $from, 'to' => date('Y-m-t', (int) strtotime($from))];
    }

    /**
     * @return array{locked_at: string|null, blocking_anomalies: int, warning_anomalies: int, overridden: bool}
     */
    private function reconciliation(PayrollReconciliation $snapshot): array
    {
        return [
            'locked_at' => $snapshot->locked_at?->toIso8601String(),
            'blocking_anomalies' => $snapshot->blocking_count,
            'warning_anomalies' => $snapshot->warning_count,
            'overridden' => $snapshot->override_reason !== null,
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $employees
     * @return array<string, mixed>
     */
    private function totals(array $employees): array
    {
        return PayableHours::sum(array_map(static fn (array $row): PayableHours => PayableHours::fromArray((array) $row['breakdown']), $employees))->toArray();
    }

    private function companyName(): string
    {
        $tenant = Tenant::query()->find($this->tenantContext->getTenantId());

        return $tenant === null ? '' : (string) ($tenant->legal_name ?? $tenant->name);
    }
}
