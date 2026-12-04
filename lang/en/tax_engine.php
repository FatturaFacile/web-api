<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'List retrieved successfully.',
        'loaded' => 'Data retrieved successfully.',
        'determined' => 'The tax treatment was determined.',
        'split_calculated' => 'The pro rata split was calculated.',
        'transaction_recorded' => 'The cross-border transaction was recorded.',
        'interval_saved' => 'The rate interval was saved.',
        'interval_deleted' => 'The rate interval was deleted.',
        'settings_saved' => 'The cross-border settings were saved.',
        'rates_stored' => 'The exchange rates were stored.',
        'return_compiled' => 'The return was compiled.',
        'xml_exported' => 'The XML file was exported.',
        'return_submitted' => 'The return was marked as submitted.',
    ],

    'errors' => [
        'invalid_amount' => 'The amount ":value" is not valid.',
        'invalid_rate' => 'The rate ":value" is not valid.',
        'invalid_period' => 'The period from :from to :to is not valid.',
        'no_rule_matched' => 'No rule of the decision matrix matches this supply (seller :seller, destination :ship_to, buyer :buyer).',
        'no_strategy' => 'No compliance strategy supports a seller in :seller.',
        'decision_matrix_empty' => 'The decision matrix has no active rule.',
        'vat_code_not_found' => 'The VAT code :code does not exist.',
        'rule_without_vat_code' => 'The rule :rule has a fixed rate but no VAT code.',
        'no_vat_code_for_country' => 'There is no VAT code of category :category for :country.',
        'no_rate_for_date' => 'No rate is valid on :date: the rate history has a gap.',
        'exchange_rate_missing' => 'No ECB rate for :currency is available on :date or in the week before.',
        'not_cross_border' => 'The seller and the destination are both in :country: the line is not a cross-border supply.',
        'invalid_quarter' => 'The quarter ":quarter" is not valid (use YYYY-Q1 to YYYY-Q4).',
        'return_locked' => 'The return of :quarter was already submitted and cannot be compiled again.',
        'return_not_found' => 'The return was not found.',
        'return_not_ready' => 'The return of :quarter has no lines to export: compile it first.',
        'return_not_exported' => 'The return of :quarter must be exported before it is marked as submitted.',
        'xml_not_exported' => 'The return of :quarter has no exported XML file.',
        'identification_number_missing' => 'The VAT identification number of the company is missing: enter it in the cross-border settings.',
        'xsd_missing' => 'The schema file of the OSS / IOSS return is missing.',
        'oss_xml_invalid' => 'The XML does not match the schema (:count errors, first: :first).',
        'interval_not_found' => 'The rate interval was not found.',
        'interval_overlap' => 'The interval overlaps the existing interval from :from to :to.',
        'global_reference_read_only' => 'The global reference rates are read-only: change the copy of the company.',
    ],
];
