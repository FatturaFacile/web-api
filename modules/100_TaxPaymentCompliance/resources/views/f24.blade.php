<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <title>{{ $text['DOC.TITLE'] ?? '' }} {{ $f24['reference'] }}</title>
    <style>
        @page { margin: 18px 22px; }
        body { font-family: DejaVu Sans, sans-serif; font-size: 8px; color: #111; }
        h1 { font-size: 12px; margin: 0 0 4px 0; text-align: center; letter-spacing: 1px; }
        .box { border: 1.2px solid #111; margin-bottom: 6px; }
        .box-title { background: #e6e6e6; border-bottom: 1px solid #111; padding: 2px 4px; font-weight: bold; text-transform: uppercase; }
        table { width: 100%; border-collapse: collapse; }
        th, td { border: 0.6px solid #555; padding: 2px 3px; }
        th { background: #f3f3f3; font-size: 7px; text-align: center; }
        td.num { text-align: right; font-family: DejaVu Sans Mono, monospace; }
        td.code { text-align: center; font-weight: bold; }
        .meta td { border: 0; padding: 1px 4px; }
        .total td { font-weight: bold; background: #f3f3f3; }
        .net { font-size: 10px; }
    </style>
</head>
<body>
    <h1>{{ $text['DOC.TITLE'] ?? '' }}</h1>

    <div class="box">
        <div class="box-title">{{ $text['DOC.TAXPAYER'] ?? '' }}</div>
        <table class="meta">
            <tr>
                <td>{{ $text['DOC.FISCAL_CODE'] ?? '' }}: <strong>{{ $f24['taxpayer_fiscal_code'] }}</strong></td>
                <td>{{ $text['DOC.VAT_NUMBER'] ?? '' }}: <strong>{{ $f24['vat_number'] }}</strong></td>
                <td>{{ $text['DOC.NAME'] ?? '' }}: <strong>{{ $f24['taxpayer_name'] }}</strong></td>
            </tr>
            <tr>
                <td>{{ $text['DOC.PAYMENT_DATE'] ?? '' }}: <strong>{{ $f24['payment_due_date'] }}</strong></td>
                <td>{{ $text['DOC.CHANNEL'] ?? '' }}: <strong>{{ $channel }}</strong></td>
                <td>{{ $text['DOC.REFERENCE'] ?? '' }}: <strong>{{ $f24['reference'] }}</strong></td>
            </tr>
        </table>
    </div>

    @foreach ($sections as $section)
        <div class="box">
            <div class="box-title">{{ $text['DOC.SECTION.'.$section['key']] ?? $section['key'] }}</div>
            <table>
                <thead>
                    <tr>
                        <th style="width: 11%">{{ $text['DOC.COL_ENTITY'] ?? '' }}</th>
                        <th style="width: 10%">{{ $text['DOC.COL_CODE'] ?? '' }}</th>
                        <th style="width: 11%">{{ $text['DOC.COL_INSTALLMENT'] ?? '' }}</th>
                        <th style="width: 14%">{{ $text['DOC.COL_REFERENCE'] ?? '' }}</th>
                        <th style="width: 9%">{{ $text['DOC.COL_YEAR'] ?? '' }}</th>
                        <th style="width: 22%">{{ $text['DOC.COL_DEBIT'] ?? '' }}</th>
                        <th style="width: 23%">{{ $text['DOC.COL_CREDIT'] ?? '' }}</th>
                    </tr>
                </thead>
                <tbody>
                    @foreach ($section['lines'] as $line)
                        <tr>
                            <td>{{ $line['entity_code'] }}</td>
                            <td class="code">{{ $line['tax_code'] }}</td>
                            <td>{{ $line['installment'] }}</td>
                            <td>{{ $line['reference_number'] }}</td>
                            <td>{{ $line['year'] }}</td>
                            <td class="num">{{ $line['debit'] }}</td>
                            <td class="num">{{ $line['credit'] }}</td>
                        </tr>
                    @endforeach
                    <tr class="total">
                        <td colspan="5">{{ $text['DOC.SUBTOTAL'] ?? '' }}</td>
                        <td class="num">{{ $section['debit'] }}</td>
                        <td class="num">{{ $section['credit'] }}</td>
                    </tr>
                </tbody>
            </table>
        </div>
    @endforeach

    <div class="box">
        <table>
            <tr class="total"><td>{{ $text['DOC.TOTAL_DEBIT'] ?? '' }}</td><td class="num">{{ $totals['debit'] }}</td><td>{{ $text['DOC.TOTAL_CREDIT'] ?? '' }}</td><td class="num">{{ $totals['credit'] }}</td></tr>
            <tr class="total net"><td colspan="3">{{ $text['DOC.NET'] ?? '' }}</td><td class="num">{{ $totals['net'] }}</td></tr>
        </table>
    </div>
</body>
</html>
